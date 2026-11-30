using ClinicaEstetica.Api.Infra;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Application.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaEstetica.Api.Controllers;

[ApiController]
[Route("api/profissionais")]
[Authorize]
public class ProfissionaisController(ProfissionalService service) : ControllerBase
{
    [HttpGet]
    public Task<List<ProfissionalResponse>> Listar(bool incluirInativos = false, CancellationToken ct = default) =>
        service.ListarAsync(incluirInativos, ct);

    [HttpGet("{id:guid}")]
    public Task<ProfissionalResponse> Obter(Guid id, CancellationToken ct) => service.ObterAsync(id, ct);

    [HttpPost]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType<ProfissionalResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ProfissionalResponse>> Criar(ProfissionalRequest req, CancellationToken ct)
    {
        var criado = await service.CriarAsync(req, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Perfis.Administrador)]
    public Task<ProfissionalResponse> Atualizar(Guid id, ProfissionalRequest req, CancellationToken ct) => service.AtualizarAsync(id, req, ct);

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
    {
        await service.DesativarAsync(id, ct);
        return NoContent();
    }
}
