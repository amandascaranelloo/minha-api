using ClinicaEstetica.Domain.Comum;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Cliente/paciente atendido pela clínica.</summary>
public class Cliente : EntidadeDaClinica
{
    public required string Nome { get; set; }
    public string? Cpf { get; set; }
    public DateOnly? DataNascimento { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    /// <summary>Alergias, condições de saúde, cuidados especiais.</summary>
    public string? Observacoes { get; set; }
    public bool Ativo { get; set; } = true;

    public List<Agendamento> Agendamentos { get; set; } = [];
}
