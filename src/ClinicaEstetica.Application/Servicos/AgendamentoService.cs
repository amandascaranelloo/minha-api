using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Entidades;
using ClinicaEstetica.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Servicos;

public class AgendamentoService(IAppDbContext db)
{
    private const int MaxDiasNaConsulta = 93;

    public async Task<List<AgendamentoResponse>> ListarAsync(DateTimeOffset? de, DateTimeOffset? ate, Guid? profissionalId,
        Guid? clienteId, StatusAgendamento? status, CancellationToken ct)
    {
        // Padrão: de hoje (UTC) até 7 dias depois.
        var inicio = de?.UtcDateTime ?? DateTime.UtcNow.Date;
        var fim = ate?.UtcDateTime ?? inicio.AddDays(7);
        if (fim <= inicio) throw new RegraDeNegocioException("A data final precisa ser depois da data inicial.");
        if ((fim - inicio).TotalDays > MaxDiasNaConsulta)
            throw new RegraDeNegocioException($"Consulte no máximo {MaxDiasNaConsulta} dias por vez.");

        var query = ConsultaCompleta().Where(a => a.Inicio < fim && a.Fim > inicio);
        if (profissionalId is not null) query = query.Where(a => a.ProfissionalId == profissionalId);
        if (clienteId is not null) query = query.Where(a => a.ClienteId == clienteId);
        if (status is not null) query = query.Where(a => a.Status == status);

        return (await query.OrderBy(a => a.Inicio).ToListAsync(ct)).Select(ParaResponse).ToList();
    }

    /// <summary>Todos os atendimentos de um cliente, do mais recente para o mais antigo.</summary>
    public async Task<List<AgendamentoResponse>> HistoricoDoClienteAsync(Guid clienteId, CancellationToken ct)
    {
        if (!await db.Clientes.AnyAsync(c => c.Id == clienteId, ct))
            throw new NaoEncontradoException("Cliente não encontrado.");
        var lista = await ConsultaCompleta().Where(a => a.ClienteId == clienteId)
            .OrderByDescending(a => a.Inicio).Take(500).ToListAsync(ct);
        return lista.Select(ParaResponse).ToList();
    }

    public async Task<AgendamentoResponse> ObterAsync(Guid id, CancellationToken ct) => ParaResponse(await BuscarCompletoAsync(id, ct));

    public async Task<AgendamentoResponse> CriarAsync(CriarAgendamentoRequest req, CancellationToken ct)
    {
        var cliente = await db.Clientes.FirstOrDefaultAsync(c => c.Id == req.ClienteId && c.Ativo, ct)
            ?? throw new NaoEncontradoException("Cliente não encontrado ou inativo.");
        await GarantirProfissionalAtivoAsync(req.ProfissionalId, ct);
        var procedimento = await db.Procedimentos.FirstOrDefaultAsync(p => p.Id == req.ProcedimentoId && p.Ativo, ct)
            ?? throw new NaoEncontradoException("Procedimento não encontrado ou inativo.");

        var inicio = req.Inicio.UtcDateTime;
        var fim = req.Fim?.UtcDateTime ?? inicio.AddMinutes(procedimento.DuracaoMinutos);
        ValidarPeriodo(inicio, fim);
        await GarantirHorarioLivreAsync(req.ProfissionalId, cliente.Id, inicio, fim, null, ct);

        var agendamento = new Agendamento
        {
            ClienteId = cliente.Id,
            ProfissionalId = req.ProfissionalId,
            ProcedimentoId = procedimento.Id,
            Inicio = inicio,
            Fim = fim,
            Valor = req.Valor ?? procedimento.Preco,
            Observacoes = req.Observacoes
        };
        db.Agendamentos.Add(agendamento);
        await db.SaveChangesAsync(ct);
        return await ObterAsync(agendamento.Id, ct);
    }

    public async Task<AgendamentoResponse> ReagendarAsync(Guid id, ReagendarRequest req, CancellationToken ct)
    {
        var a = await BuscarAsync(id, ct);
        GarantirStatus(a, "reagendar", StatusAgendamento.Agendado, StatusAgendamento.Confirmado);

        var profissionalId = req.ProfissionalId ?? a.ProfissionalId;
        if (profissionalId != a.ProfissionalId) await GarantirProfissionalAtivoAsync(profissionalId, ct);

        var inicio = req.Inicio.UtcDateTime;
        var fim = req.Fim?.UtcDateTime ?? inicio + (a.Fim - a.Inicio);
        ValidarPeriodo(inicio, fim);
        await GarantirHorarioLivreAsync(profissionalId, a.ClienteId, inicio, fim, a.Id, ct);

        a.ProfissionalId = profissionalId;
        a.Inicio = inicio;
        a.Fim = fim;
        a.Status = StatusAgendamento.Agendado; // precisa confirmar de novo
        await db.SaveChangesAsync(ct);
        return await ObterAsync(a.Id, ct);
    }

    public Task<AgendamentoResponse> ConfirmarAsync(Guid id, CancellationToken ct) =>
        MudarStatusAsync(id, StatusAgendamento.Confirmado, "confirmar", ct, StatusAgendamento.Agendado);

    public Task<AgendamentoResponse> CancelarAsync(Guid id, CancellationToken ct) =>
        MudarStatusAsync(id, StatusAgendamento.Cancelado, "cancelar", ct, StatusAgendamento.Agendado, StatusAgendamento.Confirmado);

    public Task<AgendamentoResponse> MarcarNaoCompareceuAsync(Guid id, CancellationToken ct) =>
        MudarStatusAsync(id, StatusAgendamento.NaoCompareceu, "marcar falta", ct, StatusAgendamento.Agendado, StatusAgendamento.Confirmado);

    /// <summary>
    /// Finaliza o atendimento: muda o status para Realizado, registra os produtos usados
    /// e dá baixa no estoque. Se algum produto não tiver estoque suficiente, nada é salvo.
    /// </summary>
    public async Task<AgendamentoResponse> ConcluirAsync(Guid id, ConcluirAgendamentoRequest req, CancellationToken ct)
    {
        var a = await BuscarAsync(id, ct);
        GarantirStatus(a, "concluir", StatusAgendamento.Agendado, StatusAgendamento.Confirmado);

        var itens = req.ProdutosUtilizados ?? [];
        var idsProdutos = itens.Select(i => i.ProdutoId).Distinct().ToList();
        var produtos = await db.Produtos.Where(p => idsProdutos.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        // Soma por produto, caso o mesmo produto venha em mais de uma linha (lotes diferentes).
        foreach (var grupo in itens.GroupBy(i => i.ProdutoId))
        {
            if (!produtos.TryGetValue(grupo.Key, out var produto) || !produto.Ativo)
                throw new NaoEncontradoException($"Produto {grupo.Key} não encontrado ou inativo.");
            var total = grupo.Sum(i => i.Quantidade);
            if (produto.QuantidadeEmEstoque < total)
                throw new RegraDeNegocioException(
                    $"Estoque insuficiente de '{produto.Nome}': disponível {produto.QuantidadeEmEstoque} {produto.Unidade}, necessário {total} {produto.Unidade}.");
        }

        foreach (var item in itens)
        {
            var produto = produtos[item.ProdutoId];
            produto.MovimentarEstoque(-item.Quantidade);
            db.ProdutosUtilizados.Add(new ProdutoUtilizado
            {
                AgendamentoId = a.Id, ProdutoId = produto.Id, Quantidade = item.Quantidade, Lote = item.Lote
            });
            db.MovimentacoesEstoque.Add(new MovimentacaoEstoque
            {
                ProdutoId = produto.Id,
                Tipo = TipoMovimentacaoEstoque.SaidaPorAtendimento,
                Quantidade = -item.Quantidade,
                AgendamentoId = a.Id,
                Motivo = "Usado no atendimento"
            });
        }

        a.Status = StatusAgendamento.Realizado;
        if (req.Observacoes is not null) a.Observacoes = req.Observacoes;
        await db.SaveChangesAsync(ct);
        return await ObterAsync(a.Id, ct);
    }

    // ----------------- regras auxiliares -----------------

    /// <summary>
    /// Regra principal da agenda: o profissional não pode ter dois atendimentos ao mesmo tempo,
    /// e o cliente também não. Dois horários se sobrepõem quando um começa antes do outro terminar.
    /// Agendamentos cancelados ou com falta não ocupam a agenda.
    /// </summary>
    private async Task GarantirHorarioLivreAsync(Guid profissionalId, Guid clienteId, DateTime inicio, DateTime fim,
        Guid? ignorarAgendamentoId, CancellationToken ct)
    {
        var sobrepostos = db.Agendamentos.Where(a =>
            a.Id != ignorarAgendamentoId &&
            Agendamento.StatusQueOcupamAgenda.Contains(a.Status) &&
            a.Inicio < fim && inicio < a.Fim);

        if (await sobrepostos.AnyAsync(a => a.ProfissionalId == profissionalId, ct))
            throw new ConflitoException("O profissional já tem um atendimento nesse horário.");
        if (await sobrepostos.AnyAsync(a => a.ClienteId == clienteId, ct))
            throw new ConflitoException("O cliente já tem um atendimento nesse horário.");
    }

    private async Task GarantirProfissionalAtivoAsync(Guid profissionalId, CancellationToken ct)
    {
        if (!await db.Profissionais.AnyAsync(p => p.Id == profissionalId && p.Ativo, ct))
            throw new NaoEncontradoException("Profissional não encontrado ou inativo.");
    }

    private static void ValidarPeriodo(DateTime inicio, DateTime fim)
    {
        if (fim <= inicio) throw new RegraDeNegocioException("O fim do atendimento precisa ser depois do início.");
        if ((fim - inicio).TotalHours > 12) throw new RegraDeNegocioException("Um atendimento não pode durar mais de 12 horas.");
    }

    private static void GarantirStatus(Agendamento a, string acao, params StatusAgendamento[] permitidos)
    {
        if (!permitidos.Contains(a.Status))
            throw new RegraDeNegocioException($"Não é possível {acao} um agendamento com status '{a.Status}'.");
    }

    private async Task<AgendamentoResponse> MudarStatusAsync(Guid id, StatusAgendamento novo, string acao, CancellationToken ct,
        params StatusAgendamento[] permitidos)
    {
        var a = await BuscarAsync(id, ct);
        GarantirStatus(a, acao, permitidos);
        a.Status = novo;
        await db.SaveChangesAsync(ct);
        return await ObterAsync(id, ct);
    }

    private async Task<Agendamento> BuscarAsync(Guid id, CancellationToken ct) =>
        await db.Agendamentos.FirstOrDefaultAsync(a => a.Id == id, ct) ?? throw new NaoEncontradoException("Agendamento não encontrado.");

    private async Task<Agendamento> BuscarCompletoAsync(Guid id, CancellationToken ct) =>
        await ConsultaCompleta().FirstOrDefaultAsync(a => a.Id == id, ct) ?? throw new NaoEncontradoException("Agendamento não encontrado.");

    private IQueryable<Agendamento> ConsultaCompleta() => db.Agendamentos.AsNoTracking()
        .Include(a => a.Cliente)
        .Include(a => a.Profissional)
        .Include(a => a.Procedimento)
        .Include(a => a.ProdutosUtilizados).ThenInclude(p => p.Produto);

    private static AgendamentoResponse ParaResponse(Agendamento a) => new(
        a.Id,
        a.ClienteId, a.Cliente?.Nome ?? "",
        a.ProfissionalId, a.Profissional?.Nome ?? "",
        a.ProcedimentoId, a.Procedimento?.Nome ?? "",
        DateTime.SpecifyKind(a.Inicio, DateTimeKind.Utc), DateTime.SpecifyKind(a.Fim, DateTimeKind.Utc),
        a.Status, a.Valor, a.Observacoes,
        a.ProdutosUtilizados
            .Select(p => new ProdutoUtilizadoResponse(p.ProdutoId, p.Produto?.Nome ?? "", p.Quantidade, p.Produto?.Unidade ?? "", p.Lote))
            .ToList());
}
