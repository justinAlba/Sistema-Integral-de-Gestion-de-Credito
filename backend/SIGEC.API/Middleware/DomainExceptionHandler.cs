using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SIGEC.Domain.Exceptions;

namespace SIGEC.API.Middleware;

/// <summary>
/// Traduce las <see cref="DomainException"/> (y sus derivadas) lanzadas por los
/// handlers de CQRS a respuestas HTTP con formato ProblemDetails, sin que cada
/// controller tenga que repetir try/catch.
/// </summary>
public class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DomainException domainException)
        {
            return false;
        }

        var statusCode = domainException switch
        {
            EntidadNoEncontradaException => StatusCodes.Status404NotFound,
            DocumentoDuplicadoException => StatusCodes.Status409Conflict,
            CredencialesInvalidasException => StatusCodes.Status401Unauthorized,
            TransicionEstadoInvalidaException => StatusCodes.Status409Conflict,
            PermisoInsuficienteException => StatusCodes.Status403Forbidden,
            ConsentimientoBuroFaltanteException => StatusCodes.Status400BadRequest,
            RazonRechazoDuplicadaException => StatusCodes.Status409Conflict,
            RazonRechazoEnUsoException => StatusCodes.Status409Conflict,
            UsuarioDuplicadoException => StatusCodes.Status409Conflict,
            RolInexistenteException => StatusCodes.Status400BadRequest,
            PermisoInexistenteException => StatusCodes.Status400BadRequest,
            CodigoDuplicadoException => StatusCodes.Status409Conflict,
            RecursoEnUsoException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest,
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = domainException.GetType().Name,
                Detail = domainException.Message,
            },
            cancellationToken);

        return true;
    }
}
