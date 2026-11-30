using ClinicaEstetica.Application.Comum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ClinicaEstetica.Infrastructure.Persistencia;

/// <summary>
/// Usada só pelo comando "dotnet ef" para criar migrações (não roda na API).
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=clinica_estetica;Username=postgres;Password=postgres")
            .Options;
        return new AppDbContext(options, new SemClinica());
    }

    private sealed class SemClinica : IClinicaAtual
    {
        public Guid? ClinicaId => null;
        public Guid? UsuarioId => null;
    }
}
