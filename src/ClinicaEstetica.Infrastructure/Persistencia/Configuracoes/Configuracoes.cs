using ClinicaEstetica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicaEstetica.Infrastructure.Persistencia.Configuracoes;

// Aqui ficam as regras das tabelas: tamanhos de texto, índices, relacionamentos.
// Os índices sempre começam por ClinicaId, porque toda consulta filtra por clínica.

public class ClinicaConfig : IEntityTypeConfiguration<Clinica>
{
    public void Configure(EntityTypeBuilder<Clinica> b)
    {
        b.ToTable("clinicas");
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.Property(x => x.Cnpj).HasMaxLength(18);
        b.Property(x => x.Telefone).HasMaxLength(20);
        b.Property(x => x.Email).HasMaxLength(200);
    }
}

public class UsuarioConfig : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> b)
    {
        b.ToTable("usuarios");
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.Property(x => x.Email).HasMaxLength(200).IsRequired();
        b.Property(x => x.SenhaHash).HasMaxLength(500).IsRequired();
        b.Property(x => x.Perfil).HasConversion<string>().HasMaxLength(30);
        // E-mail único no sistema inteiro: é o que identifica a pessoa no login.
        b.HasIndex(x => x.Email).IsUnique();
        b.HasIndex(x => x.ClinicaId);
        b.HasOne(x => x.Clinica).WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ClienteConfig : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        b.ToTable("clientes");
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.Property(x => x.Cpf).HasMaxLength(14);
        b.Property(x => x.Telefone).HasMaxLength(20);
        b.Property(x => x.Email).HasMaxLength(200);
        b.Property(x => x.Observacoes).HasMaxLength(2000);
        b.HasIndex(x => new { x.ClinicaId, x.Nome });
        // O mesmo CPF pode existir em clínicas diferentes, mas não duas vezes na mesma clínica.
        b.HasIndex(x => new { x.ClinicaId, x.Cpf }).IsUnique().HasFilter("\"Cpf\" IS NOT NULL");
        b.HasOne<Clinica>().WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProfissionalConfig : IEntityTypeConfiguration<Profissional>
{
    public void Configure(EntityTypeBuilder<Profissional> b)
    {
        b.ToTable("profissionais");
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.Property(x => x.Especialidade).HasMaxLength(100);
        b.Property(x => x.RegistroProfissional).HasMaxLength(50);
        b.Property(x => x.Telefone).HasMaxLength(20);
        b.Property(x => x.Email).HasMaxLength(200);
        b.HasIndex(x => new { x.ClinicaId, x.Nome });
        b.HasOne<Clinica>().WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProcedimentoConfig : IEntityTypeConfiguration<Procedimento>
{
    public void Configure(EntityTypeBuilder<Procedimento> b)
    {
        b.ToTable("procedimentos");
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.Property(x => x.Descricao).HasMaxLength(1000);
        b.Property(x => x.Preco).HasPrecision(12, 2);
        b.HasIndex(x => new { x.ClinicaId, x.Nome });
        b.HasOne<Clinica>().WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProdutoConfig : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> b)
    {
        b.ToTable("produtos");
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.Property(x => x.Marca).HasMaxLength(100);
        b.Property(x => x.Unidade).HasMaxLength(20).IsRequired();
        b.Property(x => x.QuantidadeEmEstoque).HasPrecision(12, 3);
        b.Property(x => x.EstoqueMinimo).HasPrecision(12, 3);
        b.Property(x => x.CustoUnitario).HasPrecision(12, 2);
        b.Property(x => x.Versao).IsConcurrencyToken();
        b.HasIndex(x => new { x.ClinicaId, x.Nome });
        b.HasOne<Clinica>().WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AgendamentoConfig : IEntityTypeConfiguration<Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento> b)
    {
        b.ToTable("agendamentos");
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Valor).HasPrecision(12, 2);
        b.Property(x => x.Observacoes).HasMaxLength(2000);
        // Índices para a agenda: buscar por profissional/cliente em um período.
        b.HasIndex(x => new { x.ClinicaId, x.ProfissionalId, x.Inicio });
        b.HasIndex(x => new { x.ClinicaId, x.ClienteId, x.Inicio });
        b.HasIndex(x => new { x.ClinicaId, x.Inicio });
        b.HasOne<Clinica>().WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Cliente).WithMany(c => c.Agendamentos).HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Profissional).WithMany().HasForeignKey(x => x.ProfissionalId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Procedimento).WithMany().HasForeignKey(x => x.ProcedimentoId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProdutoUtilizadoConfig : IEntityTypeConfiguration<ProdutoUtilizado>
{
    public void Configure(EntityTypeBuilder<ProdutoUtilizado> b)
    {
        b.ToTable("produtos_utilizados");
        b.Property(x => x.Quantidade).HasPrecision(12, 3);
        b.Property(x => x.Lote).HasMaxLength(100);
        b.HasIndex(x => new { x.ClinicaId, x.ProdutoId });
        b.HasOne<Clinica>().WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Agendamento).WithMany(a => a.ProdutosUtilizados).HasForeignKey(x => x.AgendamentoId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Produto).WithMany().HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class MovimentacaoEstoqueConfig : IEntityTypeConfiguration<MovimentacaoEstoque>
{
    public void Configure(EntityTypeBuilder<MovimentacaoEstoque> b)
    {
        b.ToTable("movimentacoes_estoque");
        b.Property(x => x.Tipo).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Quantidade).HasPrecision(12, 3);
        b.Property(x => x.Motivo).HasMaxLength(300);
        b.HasIndex(x => new { x.ClinicaId, x.ProdutoId, x.CriadoEm });
        b.HasOne<Clinica>().WithMany().HasForeignKey(x => x.ClinicaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Produto).WithMany().HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Agendamento>().WithMany().HasForeignKey(x => x.AgendamentoId).OnDelete(DeleteBehavior.Restrict);
    }
}
