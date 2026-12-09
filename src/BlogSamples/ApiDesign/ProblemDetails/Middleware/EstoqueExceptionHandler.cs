// Artigo: ProblemDetails em APIs ASP.NET Core: RFC 9457
// URL: https://zocate.li/posts/2026/tratamento-erros-api-aspnet-core-problemdetails/
// Mapeamento explícito da indisponibilidade do estoque e correlação com logs.

using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace BlogSamples.ApiDesign.ProblemDetails.Middleware;

internal sealed class EstoqueIndisponivelException()
    : Exception("A dependência de estoque está indisponível.");

internal sealed class EstoqueExceptionHandler(
    IProblemDetailsService problemas,
    ILogger<EstoqueExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not EstoqueIndisponivelException)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        var escreveu = await problemas.TryWriteAsync(new()
        {
            HttpContext = httpContext,
            ProblemDetails =
            {
                Status = httpContext.Response.StatusCode,
                Type = "https://example.com/problems/estoque-indisponivel",
                Title = "Estoque temporariamente indisponível",
                Detail = "Não foi possível consultar o estoque neste momento."
            }
        });

        if (escreveu)
        {
            logger.LogWarning(exception, "Estoque indisponível. TraceId: {TraceId}",
                Activity.Current?.Id ?? httpContext.TraceIdentifier);
        }

        return escreveu;
    }
}
