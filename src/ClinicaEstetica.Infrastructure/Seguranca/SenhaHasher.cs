using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Domain.Entidades;
using Microsoft.AspNetCore.Identity;

namespace ClinicaEstetica.Infrastructure.Seguranca;

/// <summary>Guarda a senha de forma segura (hash PBKDF2 do ASP.NET Identity). A senha original nunca é salva.</summary>
public class SenhaHasher : ISenhaHasher
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string GerarHash(string senha) => _hasher.HashPassword(null!, senha);

    public bool Verificar(string senha, string hash) =>
        _hasher.VerifyHashedPassword(null!, hash, senha) != PasswordVerificationResult.Failed;
}
