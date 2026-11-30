using System.Security.Claims;
using System.Text;
using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Domain.Entidades;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClinicaEstetica.Infrastructure.Seguranca;

/// <summary>Cria o token JWT entregue no login. Ele carrega o id do usuário, a clínica e o perfil.</summary>
public class GeradorToken(IOptions<JwtConfig> opcoes) : IGeradorToken
{
    public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario)
    {
        var cfg = opcoes.Value;
        var expiraEm = DateTime.UtcNow.AddMinutes(cfg.ExpiracaoMinutos);
        var descritor = new SecurityTokenDescriptor
        {
            Issuer = cfg.Emissor,
            Audience = cfg.Publico,
            Expires = expiraEm,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Name, usuario.Nome),
                new Claim(ClaimsPersonalizadas.ClinicaId, usuario.ClinicaId.ToString()),
                new Claim(ClaimTypes.Role, usuario.Perfil.ToString())
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg.Chave)), SecurityAlgorithms.HmacSha256)
        };
        return (new JsonWebTokenHandler().CreateToken(descritor), expiraEm);
    }
}
