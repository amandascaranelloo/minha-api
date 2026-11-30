using ClinicaEstetica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Application.Comum;

/// <summary>Acesso ao banco de dados. A implementação fica na camada Infrastructure.</summary>
public interface IAppDbContext
{
    DbSet<Clinica> Clinicas { get; }
    DbSet<Usuario> Usuarios { get; }
    DbSet<Cliente> Clientes { get; }
    DbSet<Profissional> Profissionais { get; }
    DbSet<Procedimento> Procedimentos { get; }
    DbSet<Produto> Produtos { get; }
    DbSet<Agendamento> Agendamentos { get; }
    DbSet<ProdutoUtilizado> ProdutosUtilizados { get; }
    DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>Diz qual é a clínica (tenant) do usuário que está fazendo a requisição.</summary>
public interface IClinicaAtual
{
    /// <summary>Null quando ninguém está logado (ex.: tela de login).</summary>
    Guid? ClinicaId { get; }
    Guid? UsuarioId { get; }
}

public interface ISenhaHasher
{
    string GerarHash(string senha);
    bool Verificar(string senha, string hash);
}

public interface IGeradorToken
{
    (string Token, DateTime ExpiraEm) Gerar(Usuario usuario);
}
