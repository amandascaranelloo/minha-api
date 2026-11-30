using System.ComponentModel.DataAnnotations;

namespace ClinicaEstetica.Application.Dtos;

// ---------- Clientes ----------
public record ClienteRequest(
    [Required, StringLength(150)] string Nome,
    [StringLength(14)] string? Cpf,
    DateOnly? DataNascimento,
    [StringLength(20)] string? Telefone,
    [EmailAddress, StringLength(200)] string? Email,
    [StringLength(2000)] string? Observacoes);

public record ClienteResponse(Guid Id, string Nome, string? Cpf, DateOnly? DataNascimento,
    string? Telefone, string? Email, string? Observacoes, bool Ativo, DateTime CriadoEm);

// ---------- Profissionais ----------
public record ProfissionalRequest(
    [Required, StringLength(150)] string Nome,
    [StringLength(100)] string? Especialidade,
    [StringLength(50)] string? RegistroProfissional,
    [StringLength(20)] string? Telefone,
    [EmailAddress, StringLength(200)] string? Email);

public record ProfissionalResponse(Guid Id, string Nome, string? Especialidade, string? RegistroProfissional,
    string? Telefone, string? Email, bool Ativo);

// ---------- Procedimentos ----------
public record ProcedimentoRequest(
    [Required, StringLength(150)] string Nome,
    [StringLength(1000)] string? Descricao,
    [Range(5, 720)] int DuracaoMinutos,
    [Range(0, 1_000_000)] decimal Preco);

public record ProcedimentoResponse(Guid Id, string Nome, string? Descricao, int DuracaoMinutos, decimal Preco, bool Ativo);

// ---------- Produtos / estoque ----------
public record ProdutoRequest(
    [Required, StringLength(150)] string Nome,
    [StringLength(100)] string? Marca,
    [Required, StringLength(20)] string Unidade,
    [Range(0, 1_000_000)] decimal EstoqueMinimo,
    [Range(0, 1_000_000)] decimal CustoUnitario);

public record ProdutoResponse(Guid Id, string Nome, string? Marca, string Unidade, decimal QuantidadeEmEstoque,
    decimal EstoqueMinimo, decimal CustoUnitario, bool EstoqueBaixo, bool Ativo);

public record EntradaEstoqueRequest(
    [Range(0.001, 1_000_000)] decimal Quantidade,
    [StringLength(300)] string? Motivo);

public record AjusteEstoqueRequest(
    [Range(0, 1_000_000)] decimal NovaQuantidade,
    [Required, StringLength(300)] string Motivo);

public record MovimentacaoEstoqueResponse(Guid Id, Guid ProdutoId, string Tipo, decimal Quantidade,
    string? Motivo, Guid? AgendamentoId, DateTime Data);
