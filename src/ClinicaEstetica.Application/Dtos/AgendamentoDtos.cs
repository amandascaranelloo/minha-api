using System.ComponentModel.DataAnnotations;
using ClinicaEstetica.Domain.Enums;

namespace ClinicaEstetica.Application.Dtos;

/// <summary>
/// Para marcar um horário. Se "Fim" não for informado, é calculado pela duração do procedimento.
/// Se "Valor" não for informado, usa o preço do procedimento.
/// Envie as datas com fuso, ex.: "2026-12-01T14:00:00-03:00".
/// </summary>
public record CriarAgendamentoRequest(
    [Required] Guid ClienteId,
    [Required] Guid ProfissionalId,
    [Required] Guid ProcedimentoId,
    [Required] DateTimeOffset Inicio,
    DateTimeOffset? Fim,
    [Range(0, 1_000_000)] decimal? Valor,
    [StringLength(2000)] string? Observacoes);

public record ReagendarRequest(
    [Required] DateTimeOffset Inicio,
    DateTimeOffset? Fim,
    Guid? ProfissionalId);

public record ProdutoUtilizadoRequest(
    [Required] Guid ProdutoId,
    [Range(0.001, 1_000_000)] decimal Quantidade,
    [StringLength(100)] string? Lote);

/// <summary>Finaliza o atendimento e dá baixa no estoque dos produtos usados.</summary>
public record ConcluirAgendamentoRequest(
    List<ProdutoUtilizadoRequest>? ProdutosUtilizados,
    [StringLength(2000)] string? Observacoes);

public record ProdutoUtilizadoResponse(Guid ProdutoId, string NomeProduto, decimal Quantidade, string Unidade, string? Lote);

public record AgendamentoResponse(
    Guid Id,
    Guid ClienteId, string NomeCliente,
    Guid ProfissionalId, string NomeProfissional,
    Guid ProcedimentoId, string NomeProcedimento,
    DateTime Inicio, DateTime Fim,
    StatusAgendamento Status, decimal Valor, string? Observacoes,
    IReadOnlyList<ProdutoUtilizadoResponse> ProdutosUtilizados);
