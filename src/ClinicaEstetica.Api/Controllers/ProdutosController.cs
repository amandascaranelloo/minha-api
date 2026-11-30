using ClinicaEstetica.Api.Infra;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Application.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaEstetica.Api.Controllers;

[ApiController]
[Route("api/produtos")]
[Authorize]
public class ProdutosController(ProdutoService service) : ControllerBase
{
    /// <summary>Lista produtos. Use somenteEstoqueBaixo=true para ver o que precisa comprar.</summary>
    [HttpGet]
    public Task<List<ProdutoResponse>> Listar(bool incluirInativos = false, bool somenteEstoqueBaixo = false, CancellationToken ct = default) =>
        service.ListarAsync(incluirInativos, somenteEstoqueBaixo, ct);

    [HttpGet("{id:guid}")]
    public Task<ProdutoResponse> Obter(Guid id, CancellationToken ct) => service.ObterAsync(id, ct);

    /// <summary>Cadastra o produto (começa com estoque zero; registre a compra em "entrada").</summary>
    [HttpPost]
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    [ProducesResponseType<ProdutoResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ProdutoResponse>> Criar(ProdutoRequest req, CancellationToken ct)
    {
        var criado = await service.CriarAsync(req, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    public Task<ProdutoResponse> Atualizar(Guid id, ProdutoRequest req, CancellationToken ct) => service.AtualizarAsync(id, req, ct);

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
    {
        await service.DesativarAsync(id, ct);
        return NoContent();
    }

    /// <summary>Registra a chegada de produto (compra). Soma ao estoque.</summary>
    [HttpPost("{id:guid}/entrada")]
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    public Task<ProdutoResponse> Entrada(Guid id, EntradaEstoqueRequest req, CancellationToken ct) => service.RegistrarEntradaAsync(id, req, ct);

    /// <summary>Corrige o estoque para a quantidade contada (perda, vencimento, erro).</summary>
    [HttpPost("{id:guid}/ajuste")]
    [Authorize(Roles = Perfis.Administrador)]
    public Task<ProdutoResponse> Ajuste(Guid id, AjusteEstoqueRequest req, CancellationToken ct) => service.AjustarEstoqueAsync(id, req, ct);

    /// <summary>Histórico de entradas e saídas do produto.</summary>
    [HttpGet("{id:guid}/movimentacoes")]
    public Task<List<MovimentacaoEstoqueResponse>> Movimentacoes(Guid id, CancellationToken ct) => service.ListarMovimentacoesAsync(id, ct);
}
