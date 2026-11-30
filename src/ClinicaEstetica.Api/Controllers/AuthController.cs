using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Application.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaEstetica.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(AuthService service) : ControllerBase
{
    /// <summary>Cadastra uma nova clínica e o usuário administrador dela. Já devolve o token de acesso.</summary>
    [HttpPost("registrar-clinica")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TokenResponse>> RegistrarClinica(RegistrarClinicaRequest req, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await service.RegistrarClinicaAsync(req, ct));

    /// <summary>Entra no sistema com e-mail e senha. Devolve o token para usar no botão "Authorize".</summary>
    [HttpPost("login")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest req, CancellationToken ct) =>
        Ok(await service.LoginAsync(req, ct));
}
