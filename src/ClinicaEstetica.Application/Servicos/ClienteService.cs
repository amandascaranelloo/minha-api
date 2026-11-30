using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Servicos;

public class ClienteService(IAppDbContext db)
{
    public async Task<ResultadoPaginado<ClienteResponse>> ListarAsync(string? busca, bool incluirInativos, int pagina, int tamanho, CancellationToken ct)
    {
        (pagina, tamanho) = Paginacao.Normalizar(pagina, tamanho);
        var query = db.Clientes.AsNoTracking();
        if (!incluirInativos) query = query.Where(c => c.Ativo);
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            query = query.Where(c => c.Nome.ToLower().Contains(termo)
                || (c.Cpf != null && c.Cpf.Contains(termo))
                || (c.Telefone != null && c.Telefone.Contains(termo)));
        }

        var total = await query.CountAsync(ct);
        var itens = await query.OrderBy(c => c.Nome).Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync(ct);
        return new(itens.Select(ParaResponse).ToList(), pagina, tamanho, total);
    }

    public async Task<ClienteResponse> ObterAsync(Guid id, CancellationToken ct) => ParaResponse(await BuscarAsync(id, ct));

    public async Task<ClienteResponse> CriarAsync(ClienteRequest req, CancellationToken ct)
    {
        await ValidarCpfUnicoAsync(req.Cpf, null, ct);
        var cliente = new Cliente { Nome = req.Nome.Trim() };
        Aplicar(cliente, req);
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync(ct);
        return ParaResponse(cliente);
    }

    public async Task<ClienteResponse> AtualizarAsync(Guid id, ClienteRequest req, CancellationToken ct)
    {
        var cliente = await BuscarAsync(id, ct);
        await ValidarCpfUnicoAsync(req.Cpf, id, ct);
        Aplicar(cliente, req);
        await db.SaveChangesAsync(ct);
        return ParaResponse(cliente);
    }

    /// <summary>Não apagamos de verdade: o histórico de atendimentos precisa continuar existindo.</summary>
    public async Task DesativarAsync(Guid id, CancellationToken ct)
    {
        var cliente = await BuscarAsync(id, ct);
        cliente.Ativo = false;
        await db.SaveChangesAsync(ct);
    }

    private async Task<Cliente> BuscarAsync(Guid id, CancellationToken ct) =>
        await db.Clientes.FirstOrDefaultAsync(c => c.Id == id, ct) ?? throw new NaoEncontradoException("Cliente não encontrado.");

    private async Task ValidarCpfUnicoAsync(string? cpf, Guid? ignorarId, CancellationToken ct)
    {
        var limpo = SomenteDigitos(cpf);
        if (limpo is null) return;
        if (await db.Clientes.AnyAsync(c => c.Cpf == limpo && c.Id != ignorarId, ct))
            throw new ConflitoException("Já existe um cliente com este CPF nesta clínica.");
    }

    private static void Aplicar(Cliente c, ClienteRequest req)
    {
        c.Nome = req.Nome.Trim();
        c.Cpf = SomenteDigitos(req.Cpf);
        c.DataNascimento = req.DataNascimento;
        c.Telefone = req.Telefone;
        c.Email = req.Email;
        c.Observacoes = req.Observacoes;
    }

    private static string? SomenteDigitos(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        var digitos = new string(valor.Where(char.IsDigit).ToArray());
        return digitos.Length == 0 ? null : digitos;
    }

    internal static ClienteResponse ParaResponse(Cliente c) =>
        new(c.Id, c.Nome, c.Cpf, c.DataNascimento, c.Telefone, c.Email, c.Observacoes, c.Ativo, c.CriadoEm);
}
