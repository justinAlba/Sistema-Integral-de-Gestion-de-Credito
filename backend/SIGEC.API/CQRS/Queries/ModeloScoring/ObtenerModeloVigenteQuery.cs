using MediatR;
using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Queries.ModeloScoring;

public record ObtenerModeloVigenteQuery : IRequest<ModeloScoringDto>;
