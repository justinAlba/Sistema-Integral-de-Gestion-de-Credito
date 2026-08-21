using MediatR;
using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Queries.ModeloScoring;

/// <summary>Todas las versiones, más reciente primero — sin el árbol completo (ver ObtenerVersionModeloQuery).</summary>
public record ObtenerHistorialModelosQuery : IRequest<IReadOnlyList<ModeloScoringResumenDto>>;
