using lab14_c_.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace lab14_c_.Common
{
    /// <summary>
    /// Traduce las excepciones a respuestas ProblemDetails (RFC 7807),
    /// así los controladores no necesitan try/catch.
    /// </summary>
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // Las páginas MVC siguen usando /Home/Error; solo las rutas /api responden JSON.
            if (!httpContext.Request.Path.StartsWithSegments("/api"))
                return false;

            var (status, title) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
                BusinessException => (StatusCodes.Status409Conflict, "Regla de negocio no cumplida"),
                _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Error no controlado");

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "Ocurrió un error inesperado."
                    : exception.Message,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = status;
            await httpContext.Response.WriteAsJsonAsync(problem, (System.Text.Json.JsonSerializerOptions?)null,
                "application/problem+json", cancellationToken);
            return true;
        }
    }
}
