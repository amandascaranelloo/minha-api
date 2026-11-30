using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Entidades;
using ClinicaEstetica.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Servicos;

public class AuthService(IAppDbContext db, ISenhaHasher hasher, IGeradorToken geradorToken)
{
    /// <summary>
    /// Cadastro de uma nova clínica no sistema (o "assinar o SaaS").
    /// Cria a clínica e o primeiro usuário, que é o Administrador dela.
    /// </summary>
    public async Task<TokenResponse> RegistrarClinicaAsync(RegistrarClinicaRequest req, CancellationToken ct)
    {
        var email = NormalizarEmail(req.Email);
        // IgnoreQueryFilters: o e-mail precisa ser único no sistema todo, não só na clínica.
        if (await db.Usuarios.IgnoreQueryFilters().AnyAsync(u => u.Email == email, ct))
            throw new ConflitoException("Já existe um usuário com este e-mail.");

        var clinica = new Clinica { Nome = req.NomeClinica.Trim(), Cnpj = req.Cnpj, Telefone = req.Telefone, Email = email };
        var admin = new Usuario
        {
            ClinicaId = clinica.Id,
            Nome = req.NomeAdministrador.Trim(),
            Email = email,
            Perfil = PerfilUsuario.Administrador,
            SenhaHash = hasher.GerarHash(req.Senha)
        };

        db.Clinicas.Add(clinica);
        db.Usuarios.Add(admin);
        await db.SaveChangesAsync(ct);

        return CriarToken(admin);
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest req, CancellationToken ct)
    {
        var email = NormalizarEmail(req.Email);
        var usuario = await db.Usuarios.IgnoreQueryFilters()
            .Include(u => u.Clinica)
            .FirstOrDefaultAsync(u => u.Email == email, ct);

        if (usuario is null || !usuario.Ativo || usuario.Clinica is not { Ativa: true }
            || !hasher.Verificar(req.Senha, usuario.SenhaHash))
            throw new CredenciaisInvalidasException();

        return CriarToken(usuario);
    }

    private TokenResponse CriarToken(Usuario usuario)
    {
        var (token, expiraEm) = geradorToken.Gerar(usuario);
        return new TokenResponse(token, expiraEm, UsuarioService.ParaResponse(usuario));
    }

    internal static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
}
