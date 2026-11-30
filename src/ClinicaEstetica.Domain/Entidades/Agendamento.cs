using ClinicaEstetica.Domain.Comum;
using ClinicaEstetica.Domain.Enums;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Uma consulta/atendimento marcado na agenda.</summary>
public class Agendamento : EntidadeDaClinica
{
    public Guid ClienteId { get; set; }
    public Guid ProfissionalId { get; set; }
    public Guid ProcedimentoId { get; set; }

    /// <summary>Início e fim sempre guardados em UTC.</summary>
    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }

    public StatusAgendamento Status { get; set; } = StatusAgendamento.Agendado;
    public decimal Valor { get; set; }
    public string? Observacoes { get; set; }

    public Cliente? Cliente { get; set; }
    public Profissional? Profissional { get; set; }
    public Procedimento? Procedimento { get; set; }
    public List<ProdutoUtilizado> ProdutosUtilizados { get; set; } = [];

    /// <summary>Status que ainda ocupam horário na agenda.</summary>
    public static readonly StatusAgendamento[] StatusQueOcupamAgenda =
        [StatusAgendamento.Agendado, StatusAgendamento.Confirmado, StatusAgendamento.Realizado];
}
