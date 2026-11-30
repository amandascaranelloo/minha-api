namespace ClinicaEstetica.Api.Infra;

/// <summary>Combinações de perfis usadas no [Authorize(Roles = ...)].</summary>
public static class Perfis
{
    public const string Administrador = "Administrador";
    public const string AdminOuRecepcao = "Administrador,Recepcao";
}
