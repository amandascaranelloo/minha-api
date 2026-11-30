using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicaEstetica.Application.Dtos;

namespace ClinicaEstetica.Tests;

public static class Ajudantes
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    /// <summary>Cria uma clínica nova e devolve um HttpClient já logado como Administrador dela.</summary>
    public static async Task<HttpClient> NovaClinicaLogadaAsync(this ApiFactory factory, string nome)
    {
        var client = factory.CreateClient();
        var email = $"{Guid.NewGuid():N}@teste.com";
        var resp = await client.PostAsJsonAsync("/api/auth/registrar-clinica",
            new RegistrarClinicaRequest(nome, null, null, "Admin " + nome, email, "SenhaForte123"), Json);
        resp.EnsureSuccessStatusCode();
        var token = (await resp.Content.ReadFromJsonAsync<TokenResponse>(Json))!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
        return client;
    }

    public static async Task<T> PostOkAsync<T>(this HttpClient client, string url, object corpo)
    {
        var resp = await client.PostAsJsonAsync(url, corpo, Json);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"{url} -> {(int)resp.StatusCode}: {await resp.Content.ReadAsStringAsync()}");
        return (await resp.Content.ReadFromJsonAsync<T>(Json))!;
    }

    public static async Task<T> GetOkAsync<T>(this HttpClient client, string url)
    {
        var resp = await client.GetAsync(url);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<T>(Json))!;
    }

    public static Task<HttpResponseMessage> PostJsonAsync(this HttpClient client, string url, object corpo) =>
        client.PostAsJsonAsync(url, corpo, Json);

    /// <summary>Cadastra cliente, profissional e procedimento de 60 minutos para usar nos testes de agenda.</summary>
    public static async Task<(Guid ClienteId, Guid ProfissionalId, Guid ProcedimentoId)> CadastrosBasicosAsync(this HttpClient client)
    {
        var cliente = await client.PostOkAsync<ClienteResponse>("/api/clientes",
            new ClienteRequest("Maria Silva", null, null, "11999990000", null, null));
        var prof = await client.PostOkAsync<ProfissionalResponse>("/api/profissionais",
            new ProfissionalRequest("Dra. Ana", "Biomédica", null, null, null));
        var proc = await client.PostOkAsync<ProcedimentoResponse>("/api/procedimentos",
            new ProcedimentoRequest("Limpeza de pele", null, 60, 180m));
        return (cliente.Id, prof.Id, proc.Id);
    }
}
