using System.Net;
using System.Net.Http.Json;
using ClinicaEstetica.Application.Dtos;
using ClinicaEstetica.Domain.Enums;

namespace ClinicaEstetica.Tests;

public class AgendaTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateTimeOffset Amanha14h =
        new(DateTime.UtcNow.Date.AddDays(1).AddHours(14), TimeSpan.Zero);

    [Fact]
    public async Task Nao_permite_dois_atendimentos_do_mesmo_profissional_no_mesmo_horario()
    {
        var api = await factory.NovaClinicaLogadaAsync("Agenda 1");
        var (cliente, prof, proc) = await api.CadastrosBasicosAsync();
        var outroCliente = await api.PostOkAsync<ClienteResponse>("/api/clientes",
            new ClienteRequest("João", null, null, null, null, null));

        var primeiro = await api.PostOkAsync<AgendamentoResponse>("/api/agendamentos",
            new CriarAgendamentoRequest(cliente, prof, proc, Amanha14h, null, null, null));
        Assert.Equal(Amanha14h.UtcDateTime.AddMinutes(60), primeiro.Fim); // fim calculado pela duração
        Assert.Equal(180m, primeiro.Valor); // valor = preço do procedimento

        // 14:30 sobrepõe 14:00–15:00
        var conflito = await api.PostJsonAsync("/api/agendamentos",
            new CriarAgendamentoRequest(outroCliente.Id, prof, proc, Amanha14h.AddMinutes(30), null, null, null));
        Assert.Equal(HttpStatusCode.Conflict, conflito.StatusCode);

        // 15:00 encostado no fim do anterior: pode.
        var encostado = await api.PostJsonAsync("/api/agendamentos",
            new CriarAgendamentoRequest(outroCliente.Id, prof, proc, Amanha14h.AddMinutes(60), null, null, null));
        Assert.Equal(HttpStatusCode.Created, encostado.StatusCode);
    }

    [Fact]
    public async Task Nao_permite_o_mesmo_cliente_em_dois_lugares_ao_mesmo_tempo()
    {
        var api = await factory.NovaClinicaLogadaAsync("Agenda 2");
        var (cliente, prof, proc) = await api.CadastrosBasicosAsync();
        var outroProf = await api.PostOkAsync<ProfissionalResponse>("/api/profissionais",
            new ProfissionalRequest("Dra. Bia", null, null, null, null));

        await api.PostOkAsync<AgendamentoResponse>("/api/agendamentos",
            new CriarAgendamentoRequest(cliente, prof, proc, Amanha14h, null, null, null));
        var resp = await api.PostJsonAsync("/api/agendamentos",
            new CriarAgendamentoRequest(cliente, outroProf.Id, proc, Amanha14h.AddMinutes(15), null, null, null));

        Assert.Equal(HttpStatusCode.Conflict, resp.StatusCode);
    }

    [Fact]
    public async Task Cancelar_libera_o_horario()
    {
        var api = await factory.NovaClinicaLogadaAsync("Agenda 3");
        var (cliente, prof, proc) = await api.CadastrosBasicosAsync();

        var ag = await api.PostOkAsync<AgendamentoResponse>("/api/agendamentos",
            new CriarAgendamentoRequest(cliente, prof, proc, Amanha14h, null, null, null));
        var cancelado = await api.PostOkAsync<AgendamentoResponse>($"/api/agendamentos/{ag.Id}/cancelar", new { });
        Assert.Equal(StatusAgendamento.Cancelado, cancelado.Status);

        var novo = await api.PostJsonAsync("/api/agendamentos",
            new CriarAgendamentoRequest(cliente, prof, proc, Amanha14h, null, null, null));
        Assert.Equal(HttpStatusCode.Created, novo.StatusCode);
    }

    [Fact]
    public async Task Concluir_atendimento_da_baixa_no_estoque()
    {
        var api = await factory.NovaClinicaLogadaAsync("Estoque 1");
        var (cliente, prof, proc) = await api.CadastrosBasicosAsync();
        var produto = await api.PostOkAsync<ProdutoResponse>("/api/produtos",
            new ProdutoRequest("Ácido hialurônico", "Marca X", "ml", 2m, 50m));
        await api.PostOkAsync<ProdutoResponse>($"/api/produtos/{produto.Id}/entrada", new EntradaEstoqueRequest(10m, "Compra"));

        var ag = await api.PostOkAsync<AgendamentoResponse>("/api/agendamentos",
            new CriarAgendamentoRequest(cliente, prof, proc, Amanha14h, null, null, null));

        // Pedir mais do que tem: recusa e não altera nada.
        var semEstoque = await api.PostJsonAsync($"/api/agendamentos/{ag.Id}/concluir",
            new ConcluirAgendamentoRequest([new ProdutoUtilizadoRequest(produto.Id, 11m, null)], null));
        Assert.Equal(HttpStatusCode.BadRequest, semEstoque.StatusCode);
        Assert.Equal(10m, (await api.GetOkAsync<ProdutoResponse>($"/api/produtos/{produto.Id}")).QuantidadeEmEstoque);

        var concluido = await api.PostOkAsync<AgendamentoResponse>($"/api/agendamentos/{ag.Id}/concluir",
            new ConcluirAgendamentoRequest([new ProdutoUtilizadoRequest(produto.Id, 8.5m, "L123")], "Tudo certo"));
        Assert.Equal(StatusAgendamento.Realizado, concluido.Status);
        Assert.Single(concluido.ProdutosUtilizados);

        var depois = await api.GetOkAsync<ProdutoResponse>($"/api/produtos/{produto.Id}");
        Assert.Equal(1.5m, depois.QuantidadeEmEstoque);
        Assert.True(depois.EstoqueBaixo);

        var movs = await api.GetOkAsync<List<MovimentacaoEstoqueResponse>>($"/api/produtos/{produto.Id}/movimentacoes");
        Assert.Equal(2, movs.Count);

        var historico = await api.GetOkAsync<List<AgendamentoResponse>>($"/api/clientes/{cliente}/historico");
        Assert.Single(historico);
    }

    [Fact]
    public async Task Recepcao_nao_pode_cadastrar_profissional()
    {
        var admin = await factory.NovaClinicaLogadaAsync("Perfis 1");
        var email = $"{Guid.NewGuid():N}@teste.com";
        await admin.PostOkAsync<UsuarioResponse>("/api/usuarios",
            new CriarUsuarioRequest("Recepcionista", email, "SenhaForte123", PerfilUsuario.Recepcao));

        var recepcao = factory.CreateClient();
        var token = await recepcao.PostOkAsync<TokenResponse>("/api/auth/login", new LoginRequest(email, "SenhaForte123"));
        recepcao.DefaultRequestHeaders.Authorization = new("Bearer", token.Token);

        var resp = await recepcao.PostJsonAsync("/api/profissionais", new ProfissionalRequest("X", null, null, null, null));
        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);

        // mas pode cadastrar cliente
        var cliente = await recepcao.PostJsonAsync("/api/clientes", new ClienteRequest("Y", null, null, null, null, null));
        Assert.Equal(HttpStatusCode.Created, cliente.StatusCode);
    }

    [Fact]
    public async Task Login_com_senha_errada_responde_401()
    {
        var client = factory.CreateClient();
        var resp = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("ninguem@teste.com", "errada123"));
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
