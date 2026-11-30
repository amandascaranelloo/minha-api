using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Domain.Comum;
using ClinicaEstetica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Infrastructure.Persistencia;

/// <summary>
/// Banco de dados da aplicação.
///
/// COMO FUNCIONA O MULTI-CLÍNICA (multi-tenant):
/// 1. Toda tabela de dados da clínica tem a coluna ClinicaId.
/// 2. Ao LER, um "filtro global" adiciona automaticamente "WHERE ClinicaId = (clínica do usuário logado)"
///    em todas as consultas. Assim é impossível, por esquecimento, mostrar dados de outra clínica.
/// 3. Ao SALVAR um registro novo, o ClinicaId é preenchido automaticamente com a clínica do usuário logado,
///    e não é possível gravar/alterar um registro de outra clínica.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options, IClinicaAtual clinicaAtual)
    : DbContext(options), IAppDbContext
{
    public DbSet<Clinica> Clinicas => Set<Clinica>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Procedimento> Procedimentos => Set<Procedimento>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<ProdutoUtilizado> ProdutosUtilizados => Set<ProdutoUtilizado>();
    public DbSet<MovimentacaoEstoque> MovimentacoesEstoque => Set<MovimentacaoEstoque>();

    /// <summary>Usado pelos filtros globais. O EF lê este valor a cada consulta.</summary>
    private Guid? ClinicaIdAtual => clinicaAtual.ClinicaId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Filtro global por clínica. Se não há clínica logada, nada é retornado.
        modelBuilder.Entity<Usuario>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
        modelBuilder.Entity<Cliente>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
        modelBuilder.Entity<Profissional>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
        modelBuilder.Entity<Procedimento>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
        modelBuilder.Entity<Produto>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
        modelBuilder.Entity<Agendamento>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
        modelBuilder.Entity<ProdutoUtilizado>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
        modelBuilder.Entity<MovimentacaoEstoque>().HasQueryFilter(e => e.ClinicaId == ClinicaIdAtual);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AplicarRegrasAntesDeSalvar();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        AplicarRegrasAntesDeSalvar();
        return base.SaveChanges();
    }

    private void AplicarRegrasAntesDeSalvar()
    {
        var agora = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<IPertenceAClinica>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.ClinicaId == Guid.Empty)
                    {
                        entry.Entity.ClinicaId = ClinicaIdAtual
                            ?? throw new InvalidOperationException("Não há clínica logada para associar o registro.");
                    }
                    else if (ClinicaIdAtual is not null && entry.Entity.ClinicaId != ClinicaIdAtual)
                    {
                        throw new InvalidOperationException("Tentativa de criar registro em outra clínica.");
                    }
                    break;

                case EntityState.Modified:
                case EntityState.Deleted:
                    var original = (Guid)entry.OriginalValues[nameof(IPertenceAClinica.ClinicaId)]!;
                    if (original != ClinicaIdAtual || entry.Entity.ClinicaId != original)
                        throw new InvalidOperationException("Tentativa de alterar registro de outra clínica.");
                    break;
            }
        }

        foreach (var entry in ChangeTracker.Entries<EntidadeBase>())
        {
            if (entry.State == EntityState.Modified) entry.Entity.AtualizadoEm = agora;
        }
    }
}
