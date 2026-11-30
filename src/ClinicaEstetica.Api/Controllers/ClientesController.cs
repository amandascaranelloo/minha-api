using ClinicaEstetica.Api.Infra;
using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Application.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaEstetica.Api.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize]
public class ClientesController(ClienteService service, AgendamentoService agendamentos) : ControllerBase
{
    /// <summary>Lista clientes. "busca" procura por nome, CPF ou telefone.</summary>
    [HttpGet]
    public Task<ResultadoPaginado<ClienteResponse>> Listar(string? busca, bool incluirInativos = false,
        int pagina = 1, int tamanhoPagina = 20, CancellationToken ct = default) =>
        service.ListarAsync(busca, incluirInativos, pagina, tamanhoPagina, ct);

    [HttpGet("{id:guid}")]
    public Task<ClienteResponse> Obter(Guid id, CancellationToken ct) => service.ObterAsync(id, ct);

    /// <summary>Histórico de atendimentos do cliente (inclui produtos usados).</summary>
    [HttpGet("{id:guid}/historico")]
    public Task<List<AgendamentoResponse>> Historico(Guid id, CancellationToken ct) => agendamentos.HistoricoDoClienteAsync(id, ct);

    [HttpPost]
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    [ProducesResponseType<ClienteResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ClienteResponse>> Criar(ClienteRequest req, CancellationToken ct)
    {
        var criado = await service.CriarAsync(req, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    public Task<ClienteResponse> Atualizar(Guid id, ClienteRequest req, CancellationToken ct) => service.AtualizarAsync(id, req, ct);

    /// <summary>Desativa o cliente (o histórico é mantido).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
    {
        await service.DesativarAsync(id, ct);
        return NoContent();
    }
}
