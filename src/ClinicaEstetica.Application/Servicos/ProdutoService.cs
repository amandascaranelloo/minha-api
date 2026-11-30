using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Entidades;
using ClinicaEstetica.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Servicos;

public class ProdutoService(IAppDbContext db)
{
    public async Task<List<ProdutoResponse>> ListarAsync(bool incluirInativos, bool somenteEstoqueBaixo, CancellationToken ct)
    {
        var query = db.Produtos.AsNoTracking();
        if (!incluirInativos) query = query.Where(p => p.Ativo);
        var produtos = await query.OrderBy(p => p.Nome).ToListAsync(ct);
        if (somenteEstoqueBaixo) produtos = produtos.Where(EstaComEstoqueBaixo).ToList();
        return produtos.Select(ParaResponse).ToList();
    }

    public async Task<ProdutoResponse> ObterAsync(Guid id, CancellationToken ct) => ParaResponse(await BuscarAsync(id, ct));

    /// <summary>Cria o produto com estoque zero. Use a "entrada" para registrar a primeira compra.</summary>
    public async Task<ProdutoResponse> CriarAsync(ProdutoRequest req, CancellationToken ct)
    {
        var p = new Produto { Nome = req.Nome.Trim() };
        Aplicar(p, req);
        db.Produtos.Add(p);
        await db.SaveChangesAsync(ct);
        return ParaResponse(p);
    }

    public async Task<ProdutoResponse> AtualizarAsync(Guid id, ProdutoRequest req, CancellationToken ct)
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

    /// <summary>Compra/recebimento de produto.</summary>
    public async Task<ProdutoResponse> RegistrarEntradaAsync(Guid id, EntradaEstoqueRequest req, CancellationToken ct)
    {
        var p = await BuscarAsync(id, ct);
        p.MovimentarEstoque(req.Quantidade);
        db.MovimentacoesEstoque.Add(new MovimentacaoEstoque
        {
            ProdutoId = p.Id, Tipo = TipoMovimentacaoEstoque.Entrada, Quantidade = req.Quantidade, Motivo = req.Motivo
        });
        await db.SaveChangesAsync(ct);
        return ParaResponse(p);
    }

    /// <summary>Corrige o estoque após uma contagem (perda, vencimento, erro de lançamento).</summary>
    public async Task<ProdutoResponse> AjustarEstoqueAsync(Guid id, AjusteEstoqueRequest req, CancellationToken ct)
    {
        var p = await BuscarAsync(id, ct);
        var diferenca = req.NovaQuantidade - p.QuantidadeEmEstoque;
        if (diferenca == 0) return ParaResponse(p);
        p.MovimentarEstoque(diferenca);
        db.MovimentacoesEstoque.Add(new MovimentacaoEstoque
        {
            ProdutoId = p.Id, Tipo = TipoMovimentacaoEstoque.Ajuste, Quantidade = diferenca, Motivo = req.Motivo
        });
        await db.SaveChangesAsync(ct);
        return ParaResponse(p);
    }

    public async Task<List<MovimentacaoEstoqueResponse>> ListarMovimentacoesAsync(Guid produtoId, CancellationToken ct)
    {
        await BuscarAsync(produtoId, ct);
        var movs = await db.MovimentacoesEstoque.AsNoTracking()
            .Where(m => m.ProdutoId == produtoId)
            .OrderByDescending(m => m.CriadoEm)
            .Take(500)
            .ToListAsync(ct);
        return movs.Select(m => new MovimentacaoEstoqueResponse(m.Id, m.ProdutoId, m.Tipo.ToString(), m.Quantidade, m.Motivo, m.AgendamentoId, m.CriadoEm)).ToList();
    }

    private async Task<Produto> BuscarAsync(Guid id, CancellationToken ct) =>
        await db.Produtos.FirstOrDefaultAsync(p => p.Id == id, ct) ?? throw new NaoEncontradoException("Produto não encontrado.");

    private static void Aplicar(Produto p, ProdutoRequest req)
    {
        p.Nome = req.Nome.Trim();
        p.Marca = req.Marca;
        p.Unidade = req.Unidade.Trim();
        p.EstoqueMinimo = req.EstoqueMinimo;
        p.CustoUnitario = req.CustoUnitario;
    }

    private static bool EstaComEstoqueBaixo(Produto p) => p.QuantidadeEmEstoque <= p.EstoqueMinimo;

    private static ProdutoResponse ParaResponse(Produto p) =>
        new(p.Id, p.Nome, p.Marca, p.Unidade, p.QuantidadeEmEstoque, p.EstoqueMinimo, p.CustoUnitario, EstaComEstoqueBaixo(p), p.Ativo);
}
