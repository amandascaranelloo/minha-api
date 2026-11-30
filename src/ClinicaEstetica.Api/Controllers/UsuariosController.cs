using ClinicaEstetica.Api.Infra;
using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Application.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaEstetica.Api.Controllers;

/// <summary>Usuários da clínica. Só o Administrador da clínica pode gerenciar.</summary>
[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = Perfis.Administrador)]
public class UsuariosController(UsuarioService service, IClinicaAtual clinicaAtual) : ControllerBase
{
    [HttpGet]
    public Task<List<UsuarioResponse>> Listar(CancellationToken ct) => service.ListarAsync(ct);

    [HttpPost]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<UsuarioResponse>> Criar(CriarUsuarioRequest req, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await service.CriarAsync(req, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
    {
        await service.DesativarAsync(id, clinicaAtual.UsuarioId!.Value, ct);
        return NoContent();
    }
}
