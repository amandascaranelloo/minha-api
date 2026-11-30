using ClinicaEstetica.Domain.Comum;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Quem realiza os procedimentos (esteticista, biomédica, dermatologista...).</summary>
public class Profissional : EntidadeDaClinica
{
    public required string Nome { get; set; }
    public string? Especialidade { get; set; }
    /// <summary>Registro no conselho (CRM, CRBM, etc.), se houver.</summary>
    public string? RegistroProfissional { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public bool Ativo { get; set; } = true;
}
