using ClinicaEstetica.Domain.Comum;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>A clínica cliente do sistema (o "tenant"). Cada clínica só enxerga os próprios dados.</summary>
public class Clinica : EntidadeBase
{
    public required string Nome { get; set; }
    public string? Cnpj { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public bool Ativa { get; set; } = true;
}
