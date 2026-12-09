// Artigo: ProblemDetails em APIs ASP.NET Core: RFC 9457
// URL: https://zocate.li/posts/2026/tratamento-erros-api-aspnet-core-problemdetails/
// Resultados esperados para reservas: ausência de recurso e conflito de estoque.

using System.ComponentModel.DataAnnotations;
using BlogSamples.ApiDesign.ProblemDetails.Servicos;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BlogSamples.ApiDesign.ProblemDetails;

/// <summary>Quantidade solicitada do item de demonstração.</summary>
public sealed record CriarReservaRequest
{
    /// <summary>Quantidade inteira entre 1 e 10.</summary>
    [Range(1, 10, ErrorMessage = "Informe uma quantidade entre 1 e 10.")]
    public int Quantidade { get; init; }
}

/// <summary>Reserva registrada no estoque de demonstração.</summary>
/// <param name="Id">Identificador da reserva.</param>
/// <param name="Quantidade">Quantidade reservada.</param>
public sealed record ReservaResponse(int Id, int Quantidade);

internal static class ReservaEndpoints
{
    internal static void MapReservas(this WebApplication app)
    {
        app.MapGet("/reservas/{id:int}", Consultar)
            .WithName("ConsultarReserva")
            .WithSummary("Consulta uma reserva.")
            .WithDescription("Retorna 404 quando o identificador não existe no estoque de demonstração.")
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapPost("/reservas", Criar)
            .WithName("CriarReserva")
            .WithSummary("Cria uma reserva.")
            .WithDescription("Valida a quantidade e a reserva quando há saldo suficiente.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Results<Ok<ReservaResponse>, ProblemHttpResult> Consultar(
        int id, IReservaService reservas, CancellationToken cancellationToken)
    {
        var reserva = reservas.Consultar(id, cancellationToken);
        return reserva is null
            ? TypedResults.Problem(
                type: "https://example.com/problems/reserva-nao-encontrada",
                title: "Reserva não encontrada",
                statusCode: StatusCodes.Status404NotFound)
            : TypedResults.Ok(reserva);
    }

    private static Results<Created<ReservaResponse>, ProblemHttpResult> Criar(
        CriarReservaRequest entrada, IReservaService reservas, CancellationToken cancellationToken)
    {
        var reserva = reservas.TentarCriar(entrada.Quantidade, cancellationToken);
        return reserva is null
            ? TypedResults.Problem(
                type: "https://example.com/problems/estoque-insuficiente",
                title: "Estoque insuficiente",
                statusCode: StatusCodes.Status409Conflict,
                detail: "A quantidade solicitada excede o saldo disponível.")
            : TypedResults.Created($"/reservas/{reserva.Id}", reserva);
    }
}
