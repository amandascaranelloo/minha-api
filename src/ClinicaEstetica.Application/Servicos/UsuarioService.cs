using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Servicos;

/// <summary>Usuários da clínica logada (recepção, profissionais, outros administradores).</summary>
public class UsuarioService(IAppDbContext db, ISenhaHasher hasher)
{
    public async Task<List<UsuarioResponse>> ListarAsync(CancellationToken ct) =>
        (await db.Usuarios.AsNoTracking().OrderBy(u => u.Nome).ToListAsync(ct)).Select(ParaResponse).ToList();

    public async Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest req, CancellationToken ct)
    {
        var email = AuthService.NormalizarEmail(req.Email);
        if (await db.Usuarios.IgnoreQueryFilters().AnyAsync(u => u.Email == email, ct))
            throw new ConflitoException("Já existe um usuário com este e-mail.");

        // ClinicaId é preenchido automaticamente pelo AppDbContext com a clínica do usuário logado.
        var usuario = new Usuario { Nome = req.Nome.Trim(), Email = email, Perfil = req.Perfil, SenhaHash = hasher.GerarHash(req.Senha) };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);
        return ParaResponse(usuario);
    }

    public async Task DesativarAsync(Guid id, Guid usuarioLogadoId, CancellationToken ct)
    {
        if (id == usuarioLogadoId) throw new RegraDeNegocioException("Você não pode desativar o seu próprio usuário.");
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new NaoEncontradoException("Usuário não encontrado.");
        usuario.Ativo = false;
        await db.SaveChangesAsync(ct);
    }

    internal static UsuarioResponse ParaResponse(Usuario u) => new(u.Id, u.ClinicaId, u.Nome, u.Email, u.Perfil, u.Ativo);
}
