using System.Security.Claims;
using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Infrastructure.Seguranca;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ClinicaEstetica.Api.Infra;

/// <summary>Lê a clínica e o usuário de dentro do token JWT da requisição atual.</summary>
public class ClinicaAtualHttp(IHttpContextAccessor accessor) : IClinicaAtual
{
    public Guid? ClinicaId => LerGuid(ClaimsPersonalizadas.ClinicaId);
    public Guid? UsuarioId => LerGuid(JwtRegisteredClaimNames.Sub) ?? LerGuid(ClaimTypes.NameIdentifier);

    private Guid? LerGuid(string tipo)
    {
        var usuario = accessor.HttpContext?.User;
        if (usuario?.Identity?.IsAuthenticated != true) return null;
        return Guid.TryParse(usuario.FindFirstValue(tipo), out var id) ? id : null;
    }
}
