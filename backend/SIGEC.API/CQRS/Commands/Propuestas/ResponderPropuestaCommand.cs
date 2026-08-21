using MediatR;
using SIGEC.API.Contracts.Propuestas;

namespace SIGEC.API.CQRS.Commands.Propuestas;

/// <summary>El analista acepta la recomendación, mantiene lo solicitado, o ajusta a mano.</summary>
public record ResponderPropuestaCommand(Guid PropuestaId, ResponderPropuestaRequest Datos) : IRequest<PropuestaCreditoDto>;
