using ClinicaEstetica.Application.Comum;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaEstetica.Api.Infra;

/// <summary>Transforma os erros da aplicação em respostas HTTP padronizadas (ProblemDetails).</summary>
public class TratadorDeErros(IProblemDetailsService problemDetails, ILogger<TratadorDeErros> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        var (status, titulo) = ex switch
        {
            NaoEncontradoException => (StatusCodes.Status404NotFound, "Não encontrado"),
            ConflitoException => (StatusCodes.Status409Conflict, "Conflito"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Conflito"),
            RegraDeNegocioException => (StatusCodes.Status400BadRequest, "Requisição inválida"),
            CredenciaisInvalidasException => (StatusCodes.Status401Unauthorized, "Não autorizado"),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno")
        };

        var detalhe = ex switch
        {
            DbUpdateConcurrencyException => "Outra pessoa alterou este registro ao mesmo tempo. Tente novamente.",
            _ when status == StatusCodes.Status500InternalServerError => "Ocorreu um erro inesperado.",
            _ => ex.Message
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Erro não tratado");

        http.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            Exception = ex,
            ProblemDetails = new ProblemDetails { Status = status, Title = titulo, Detail = detalhe }
        });
    }
}
