using FluentValidation;
using CoreLedger.Application.Common.Exceptions;
using CoreLedger.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CoreLedger.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = Map(exception);

        if (statusCode >= 500)
        {
            logger.LogError(exception, "Erro não tratado ao processar a requisição {Path}", httpContext.Request.Path);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["errors"] = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string Detail) Map(Exception exception) => exception switch
    {
        NotFoundException => (StatusCodes.Status404NotFound, "Recurso não encontrado", exception.Message),
        ValidationException => (StatusCodes.Status400BadRequest, "Erro de validação", "Um ou mais campos são inválidos."),
        InsufficientFundsException => (StatusCodes.Status400BadRequest, "Saldo insuficiente", exception.Message),
        CurrencyMismatchException => (StatusCodes.Status400BadRequest, "Moeda incompatível", exception.Message),
        InvalidMoneyAmountException => (StatusCodes.Status400BadRequest, "Valor inválido", exception.Message),
        ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Conflito de concorrência", exception.Message),
        DomainException => (StatusCodes.Status400BadRequest, "Regra de negócio violada", exception.Message),
        _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor", "Ocorreu um erro inesperado ao processar a requisição.")
    };
}
