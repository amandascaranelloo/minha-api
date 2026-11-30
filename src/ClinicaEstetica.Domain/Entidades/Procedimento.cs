using ClinicaEstetica.Domain.Comum;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Serviço oferecido pela clínica (limpeza de pele, botox, drenagem...).</summary>
public class Procedimento : EntidadeDaClinica
{
    public required string Nome { get; set; }
    public string? Descricao { get; set; }
    public int DuracaoMinutos { get; set; }
    public decimal Preco { get; set; }
    public bool Ativo { get; set; } = true;
}
