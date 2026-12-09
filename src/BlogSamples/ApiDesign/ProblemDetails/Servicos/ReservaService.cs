// Artigo: ProblemDetails em APIs ASP.NET Core: RFC 9457
// URL: https://zocate.li/posts/2026/tratamento-erros-api-aspnet-core-problemdetails/
// Estado em memória para reproduzir conflitos sem infraestrutura externa.

namespace BlogSamples.ApiDesign.ProblemDetails.Servicos;

internal interface IReservaService
{
    ReservaResponse? Consultar(int id, CancellationToken cancellationToken);
    ReservaResponse? TentarCriar(int quantidade, CancellationToken cancellationToken);
}

internal sealed class ReservaService : IReservaService
{
    private readonly Lock _lock = new();
    private readonly Dictionary<int, ReservaResponse> _reservas = new() { [1] = new(1, 1) };
    private int _disponiveis = 3;
    private int _proximoId = 2;

    public ReservaResponse? Consultar(int id, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return _reservas.GetValueOrDefault(id);
        }
    }

    public ReservaResponse? TentarCriar(int quantidade, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (quantidade > _disponiveis)
            {
                return null;
            }

            var reserva = new ReservaResponse(_proximoId++, quantidade);
            _reservas.Add(reserva.Id, reserva);
            _disponiveis -= quantidade;
            return reserva;
        }
    }
}
