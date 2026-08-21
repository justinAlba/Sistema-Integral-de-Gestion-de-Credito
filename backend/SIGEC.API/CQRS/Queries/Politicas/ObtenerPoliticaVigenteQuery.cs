using MediatR;
using SIGEC.API.Contracts.Politicas;

namespace SIGEC.API.CQRS.Queries.Politicas;

public record ObtenerPoliticaVigenteQuery : IRequest<PoliticaCreditoDto>;
