using ClinicaEstetica.Domain.Comum;
using ClinicaEstetica.Domain.Enums;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Pessoa que faz login no sistema (dona da clínica, recepcionista, profissional).</summary>
public class Usuario : EntidadeDaClinica
{
    public required string Nome { get; set; }
    public required string Email { get; set; }
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; }
    public bool Ativo { get; set; } = true;

    public Clinica? Clinica { get; set; }
}
