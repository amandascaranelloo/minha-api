using System.Net;
using ClinicaEstetica.Application.Comum;
using ClinicaEstetica.Application.Dtos;

namespace ClinicaEstetica.Tests;

/// <summary>O mais importante de um SaaS: uma clínica nunca pode ver ou mexer nos dados de outra.</summary>
public class IsolamentoEntreClinicasTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Clinica_nao_enxerga_clientes_de_outra_clinica()
    {
        var clinicaA = await factory.NovaClinicaLogadaAsync("Clínica A");
        var clinicaB = await factory.NovaClinicaLogadaAsync("Clínica B");

        var clienteDeA = await clinicaA.PostOkAsync<ClienteResponse>("/api/clientes",
            new ClienteRequest("Cliente da A", "123.456.789-00", null, null, null, null));

        var listaB = await clinicaB.GetOkAsync<ResultadoPaginado<ClienteResponse>>("/api/clientes");
        Assert.Empty(listaB.Itens);

        var respGet = await clinicaB.GetAsync($"/api/clientes/{clienteDeA.Id}");
        Assert.Equal(HttpStatusCode.NotFound, respGet.StatusCode);

        var respPut = await clinicaB.PutAsync($"/api/clientes/{clienteDeA.Id}",
            System.Net.Http.Json.JsonContent.Create(new ClienteRequest("Hackeado", null, null, null, null, null)));
        Assert.Equal(HttpStatusCode.NotFound, respPut.StatusCode);

        // O mesmo CPF pode existir em outra clínica.
        await clinicaB.PostOkAsync<ClienteResponse>("/api/clientes",
            new ClienteRequest("Outra pessoa", "12345678900", null, null, null, null));

        var listaA = await clinicaA.GetOkAsync<ResultadoPaginado<ClienteResponse>>("/api/clientes");
        Assert.Single(listaA.Itens);
        Assert.Equal("Cliente da A", listaA.Itens[0].Nome);
    }

    [Fact]
    public async Task Clinica_nao_consegue_agendar_usando_cadastros_de_outra_clinica()
    {
        var clinicaA = await factory.NovaClinicaLogadaAsync("Clínica A2");
        var clinicaB = await factory.NovaClinicaLogadaAsync("Clínica B2");
        var (clienteA, profA, procA) = await clinicaA.CadastrosBasicosAsync();

        var resp = await clinicaB.PostJsonAsync("/api/agendamentos",
            new CriarAgendamentoRequest(clienteA, profA, procA, DateTimeOffset.UtcNow.AddDays(1), null, null, null));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Sem_login_a_api_responde_401()
    {
        var anonimo = factory.CreateClient();
        var resp = await anonimo.GetAsync("/api/clientes");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
