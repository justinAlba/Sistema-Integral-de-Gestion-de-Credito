using MediatR;
using SIGEC.API.Contracts.Buro;

namespace SIGEC.API.CQRS.Queries.Buro;

public record ObtenerConsultaBuroPorIdQuery(Guid ConsultaId) : IRequest<ConsultaBuroDto>;
