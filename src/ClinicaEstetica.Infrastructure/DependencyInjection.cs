using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Infrastructure.Persistencia;
using ClinicaEstetica.Infrastructure.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicaEstetica.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Padrao")
            ?? throw new InvalidOperationException("Connection string 'Padrao' não configurada.");

        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(connectionString)
            // Todas as entidades são filtradas pela mesma clínica, então esse aviso do EF não se aplica aqui.
            .ConfigureWarnings(w => w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning)));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.Configure<JwtConfig>(configuration.GetSection(JwtConfig.Secao));
        services.AddSingleton<ISenhaHasher, SenhaHasher>();
        services.AddSingleton<IGeradorToken, GeradorToken>();
        return services;
    }
}
