namespace ClinicaEstetica.Domain.Comum;

/// <summary>Campos que toda tabela tem.</summary>
public abstract class EntidadeBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }
}

/// <summary>
/// Marca uma entidade que pertence a uma clínica (tenant).
/// Tudo que implementa esta interface é filtrado automaticamente pela clínica do usuário logado.
/// </summary>
public interface IPertenceAClinica
{
    Guid ClinicaId { get; set; }
}

/// <summary>Base para os dados de uma clínica (clientes, produtos, agendamentos...).</summary>
public abstract class EntidadeDaClinica : EntidadeBase, IPertenceAClinica
{
    public Guid ClinicaId { get; set; }
}
