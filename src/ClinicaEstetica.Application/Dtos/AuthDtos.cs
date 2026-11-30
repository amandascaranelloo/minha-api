using System.ComponentModel.DataAnnotations;
using ClinicaEstetica.Domain.Enums;

namespace ClinicaEstetica.Application.Dtos;

public record RegistrarClinicaRequest(
    [Required, StringLength(150)] string NomeClinica,
    [StringLength(18)] string? Cnpj,
    [StringLength(20)] string? Telefone,
    [Required, StringLength(150)] string NomeAdministrador,
    [Required, EmailAddress, StringLength(200)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Senha);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Senha);

public record TokenResponse(string Token, DateTime ExpiraEm, UsuarioResponse Usuario);

public record CriarUsuarioRequest(
    [Required, StringLength(150)] string Nome,
    [Required, EmailAddress, StringLength(200)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Senha,
    [Required] PerfilUsuario Perfil);

public record UsuarioResponse(Guid Id, Guid ClinicaId, string Nome, string Email, PerfilUsuario Perfil, bool Ativo);
