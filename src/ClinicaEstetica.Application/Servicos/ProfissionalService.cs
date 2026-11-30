using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Servicos;

public class ProfissionalService(IAppDbContext db)
{
    public async Task<List<ProfissionalResponse>> ListarAsync(bool incluirInativos, CancellationToken ct)
    {
        var query = db.Profissionais.AsNoTracking();
        if (!incluirInativos) query = query.Where(p => p.Ativo);
        return (await query.OrderBy(p => p.Nome).ToListAsync(ct)).Select(ParaResponse).ToList();
    }

    public async Task<ProfissionalResponse> ObterAsync(Guid id, CancellationToken ct) => ParaResponse(await BuscarAsync(id, ct));

    public async Task<ProfissionalResponse> CriarAsync(ProfissionalRequest req, CancellationToken ct)
    {
        var p = new Profissional { Nome = req.Nome.Trim() };
        Aplicar(p, req);
        db.Profissionais.Add(p);
        await db.SaveChangesAsync(ct);
        return ParaResponse(p);
    }

    public async Task<ProfissionalResponse> AtualizarAsync(Guid id, ProfissionalRequest req, CancellationToken ct)
    {
        var p = await BuscarAsync(id, ct);
        Aplicar(p, req);
        await db.SaveChangesAsync(ct);
        return ParaResponse(p);
    }

    public async Task DesativarAsync(Guid id, CancellationToken ct)
    {
        var p = await BuscarAsync(id, ct);
        p.Ativo = false;
        await db.SaveChangesAsync(ct);
    }

    private async Task<Profissional> BuscarAsync(Guid id, CancellationToken ct) =>
        await db.Profissionais.FirstOrDefaultAsync(p => p.Id == id, ct) ?? throw new NaoEncontradoException("Profissional não encontrado.");

    private static void Aplicar(Profissional p, ProfissionalRequest req)
    {
        p.Nome = req.Nome.Trim();
        p.Especialidade = req.Especialidade;
        p.RegistroProfissional = req.RegistroProfissional;
        p.Telefone = req.Telefone;
        p.Email = req.Email;
    }

    private static ProfissionalResponse ParaResponse(Profissional p) =>
        new(p.Id, p.Nome, p.Especialidade, p.RegistroProfissional, p.Telefone, p.Email, p.Ativo);
}
