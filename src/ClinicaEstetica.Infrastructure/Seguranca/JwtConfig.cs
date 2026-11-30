namespace ClinicaEstetica.Infrastructure.Seguranca;

/// <summary>Configurações do token de login (seção "Jwt" do appsettings).</summary>
public class JwtConfig
{
    public const string Secao = "Jwt";
    public string Emissor { get; set; } = "ClinicaEstetica";
    public string Publico { get; set; } = "ClinicaEstetica";
    /// <summary>Chave secreta com pelo menos 32 caracteres. NUNCA coloque a chave de produção no GitHub.</summary>
    public string Chave { get; set; } = string.Empty;
    public int ExpiracaoMinutos { get; set; } = 480;
}

/// <summary>Nomes dos dados que vão dentro do token.</summary>
public static class ClaimsPersonalizadas
{
    public const string ClinicaId = "clinica_id";
}
