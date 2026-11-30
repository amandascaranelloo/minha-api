using System.Text;
using System.Text.Json.Serialization;
using ClinicaEstetica.Api.Infra;
using ClinicaEstetica.Application;
using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Infrastructure;
using ClinicaEstetica.Infrastructure.Persistencia;
using ClinicaEstetica.Infrastructure.Seguranca;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------- Camadas da aplicação ----------
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IClinicaAtual, ClinicaAtualHttp>();

// ---------- Login com JWT ----------
var jwt = builder.Configuration.GetSection(JwtConfig.Secao).Get<JwtConfig>() ?? new JwtConfig();
if (jwt.Chave.Length < 32)
    throw new InvalidOperationException(
        "Configure 'Jwt:Chave' com pelo menos 32 caracteres (veja o README). Em produção use variável de ambiente.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // mantém os nomes originais ("sub", "clinica_id"...)
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Emissor,
            ValidateAudience = true,
            ValidAudience = jwt.Publico,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Chave)),
            RoleClaimType = System.Security.Claims.ClaimTypes.Role,
            NameClaimType = "name",
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

// ---------- Controllers, erros e Swagger ----------
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorDeErros>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Clínicas de Estética",
        Version = "v1",
        Description = "Gestão de clientes, profissionais, agenda, procedimentos e estoque. " +
                      "Faça login em /api/auth/login, copie o token e clique em 'Authorize'."
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole aqui apenas o token (sem a palavra Bearer)."
    });
    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
    var xml = Path.Combine(AppContext.BaseDirectory, "ClinicaEstetica.Api.xml");
    if (File.Exists(xml)) c.IncludeXmlComments(xml);
});

var app = builder.Build();

// ---------- Banco de dados ----------
// Em desenvolvimento, cria/atualiza as tabelas automaticamente ao iniciar.
if (app.Configuration.GetValue<bool>("BancoDeDados:AplicarMigracoesAoIniciar"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.DocumentTitle = "API Clínicas de Estética");
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();

/// <summary>Necessário para os testes de integração enxergarem a aplicação.</summary>
public partial class Program;
