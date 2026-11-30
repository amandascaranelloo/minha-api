using ClinicaEstetica.Domain.Comum;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Produto gasto em um atendimento (ex.: 2 ml de ácido hialurônico, lote X).</summary>
public class ProdutoUtilizado : EntidadeDaClinica
{
    public Guid AgendamentoId { get; set; }
    public Guid ProdutoId { get; set; }
    public decimal Quantidade { get; set; }
    public string? Lote { get; set; }

    public Agendamento? Agendamento { get; set; }
    public Produto? Produto { get; set; }
}
