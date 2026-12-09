// Artigo: ProblemDetails em APIs ASP.NET Core: RFC 9457
// URL: https://zocate.li/posts/2026/tratamento-erros-api-aspnet-core-problemdetails/
// Configuração do pipeline e simulação de falhas apenas para desenvolvimento.

using BlogSamples.ApiDesign.ProblemDetails;
using BlogSamples.ApiDesign.ProblemDetails.Middleware;
using BlogSamples.ApiDesign.ProblemDetails.Servicos;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<EstoqueExceptionHandler>();
builder.Services.AddValidation();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddSingleton<IReservaService, ReservaService>();
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapReservas();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapGet("/_demo/falhas/estoque", IResult (CancellationToken _) =>
        throw new EstoqueIndisponivelException()).ExcludeFromDescription();
    app.MapGet("/_demo/falhas/inesperada", IResult (CancellationToken _) =>
        throw new InvalidOperationException("Falha interna simulada para verificar o contrato."))
        .ExcludeFromDescription();
}

app.Run();
