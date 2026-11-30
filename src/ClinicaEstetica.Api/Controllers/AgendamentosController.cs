using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Application.Servicos;
using ClinicaEstetica.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaEstetica.Api.Controllers;

/// <summary>Agenda da clínica. O sistema impede dois atendimentos ao mesmo tempo para o mesmo profissional ou cliente.</summary>
[ApiController]
[Route("api/agendamentos")]
[Authorize]
public class AgendamentosController(AgendamentoService service) : ControllerBase
{
    /// <summary>
    /// Lista a agenda de um período (padrão: próximos 7 dias, máximo 93 dias).
    /// Datas com fuso, ex.: 2026-12-01T00:00:00-03:00.
    /// </summary>
    [HttpGet]
    public Task<List<AgendamentoResponse>> Listar(DateTimeOffset? de, DateTimeOffset? ate, Guid? profissionalId,
        Guid? clienteId, StatusAgendamento? status, CancellationToken ct) =>
        service.ListarAsync(de, ate, profissionalId, clienteId, status, ct);

    [HttpGet("{id:guid}")]
    public Task<AgendamentoResponse> Obter(Guid id, CancellationToken ct) => service.ObterAsync(id, ct);

    /// <summary>Marca um horário. Responde 409 se o profissional ou o cliente já estiver ocupado.</summary>
    [HttpPost]
    [ProducesResponseType<AgendamentoResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AgendamentoResponse>> Criar(CriarAgendamentoRequest req, CancellationToken ct)
    {
        var criado = await service.CriarAsync(req, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// <summary>Muda o horário (e opcionalmente o profissional).</summary>
    [HttpPut("{id:guid}/reagendar")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<AgendamentoResponse> Reagendar(Guid id, ReagendarRequest req, CancellationToken ct) => service.ReagendarAsync(id, req, ct);

    [HttpPost("{id:guid}/confirmar")]
    public Task<AgendamentoResponse> Confirmar(Guid id, CancellationToken ct) => service.ConfirmarAsync(id, ct);

    [HttpPost("{id:guid}/cancelar")]
    public Task<AgendamentoResponse> Cancelar(Guid id, CancellationToken ct) => service.CancelarAsync(id, ct);

    [HttpPost("{id:guid}/nao-compareceu")]
    public Task<AgendamentoResponse> NaoCompareceu(Guid id, CancellationToken ct) => service.MarcarNaoCompareceuAsync(id, ct);

    /// <summary>Finaliza o atendimento e dá baixa no estoque dos produtos usados.</summary>
    [HttpPost("{id:guid}/concluir")]
    public Task<AgendamentoResponse> Concluir(Guid id, ConcluirAgendamentoRequest req, CancellationToken ct) => service.ConcluirAsync(id, req, ct);
}
