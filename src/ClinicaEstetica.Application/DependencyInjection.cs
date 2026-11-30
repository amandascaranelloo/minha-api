using ClinicaEstetica.Application.Servicos;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicaEstetica.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<UsuarioService>();
        services.AddScoped<ClienteService>();
        services.AddScoped<ProfissionalService>();
        services.AddScoped<ProcedimentoService>();
        services.AddScoped<ProdutoService>();
        services.AddScoped<AgendamentoService>();
        return services;
    }
}
