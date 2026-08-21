using MediatR;
using SIGEC.API.Contracts.Politicas;

namespace SIGEC.API.CQRS.Queries.Politicas;

/// <summary>Todas las versiones, más reciente primero — para ver qué cambió y cuándo.</summary>
public record ObtenerHistorialPoliticasQuery : IRequest<IReadOnlyList<PoliticaCreditoDto>>;
