using MediatR;
using SIGEC.API.Contracts.Buro;

namespace SIGEC.API.CQRS.Commands.Buro;

public record CrearConsentimientoBuroCommand(CrearConsentimientoBuroRequest Datos) : IRequest<ConsentimientoBuroDto>;
