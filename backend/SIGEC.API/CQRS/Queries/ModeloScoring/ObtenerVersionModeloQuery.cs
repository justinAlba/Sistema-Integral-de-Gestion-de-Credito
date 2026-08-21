using MediatR;
using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Queries.ModeloScoring;

public record ObtenerVersionModeloQuery(Guid Id) : IRequest<ModeloScoringDto>;
