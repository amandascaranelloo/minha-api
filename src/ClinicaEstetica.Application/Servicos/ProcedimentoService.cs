using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Servicos;

public class ProcedimentoService(IAppDbContext db)
{
    public async Task<List<ProcedimentoResponse>> ListarAsync(bool incluirInativos, CancellationToken ct)
    {
        var query = db.Procedimentos.AsNoTracking();
        if (!incluirInativos) query = query.Where(p => p.Ativo);
        return (await query.OrderBy(p => p.Nome).ToListAsync(ct)).Select(ParaResponse).ToList();
    }

    public async Task<ProcedimentoResponse> ObterAsync(Guid id, CancellationToken ct) => ParaResponse(await BuscarAsync(id, ct));

    public async Task<ProcedimentoResponse> CriarAsync(ProcedimentoRequest req, CancellationToken ct)
    {
        var p = new Procedimento { Nome = req.Nome.Trim() };
        Aplicar(p, req);
        db.Procedimentos.Add(p);
        await db.SaveChangesAsync(ct);
        return ParaResponse(p);
    }

    public async Task<ProcedimentoResponse> AtualizarAsync(Guid id, ProcedimentoRequest req, CancellationToken ct)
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

    private async Task<Procedimento> BuscarAsync(Guid id, CancellationToken ct) =>
        await db.Procedimentos.FirstOrDefaultAsync(p => p.Id == id, ct) ?? throw new NaoEncontradoException("Procedimento não encontrado.");

    private static void Aplicar(Procedimento p, ProcedimentoRequest req)
    {
        p.Nome = req.Nome.Trim();
        p.Descricao = req.Descricao;
        p.DuracaoMinutos = req.DuracaoMinutos;
        p.Preco = req.Preco;
    }

    private static ProcedimentoResponse ParaResponse(Procedimento p) =>
        new(p.Id, p.Nome, p.Descricao, p.DuracaoMinutos, p.Preco, p.Ativo);
}
