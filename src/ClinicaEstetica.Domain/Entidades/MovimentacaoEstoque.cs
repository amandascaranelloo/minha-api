using ClinicaEstetica.Domain.Comum;
using ClinicaEstetica.Domain.Enums;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Histórico de tudo que entrou e saiu do estoque.</summary>
public class MovimentacaoEstoque : EntidadeDaClinica
{
    public Guid ProdutoId { get; set; }
    public TipoMovimentacaoEstoque Tipo { get; set; }
    /// <summary>Positivo = entrou no estoque; negativo = saiu.</summary>
    public decimal Quantidade { get; set; }
    public string? Motivo { get; set; }
    public Guid? AgendamentoId { get; set; }

    public Produto? Produto { get; set; }
}
