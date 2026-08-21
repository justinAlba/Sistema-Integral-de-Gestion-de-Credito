using MediatR;
using SIGEC.API.Contracts.Propuestas;

namespace SIGEC.API.CQRS.Commands.Propuestas;

/// <summary>Etapa 6 del flujo — genera la contrapropuesta cuando lo solicitado no cabe o no aprueba.</summary>
public record GenerarPropuestaCommand(Guid SolicitudId) : IRequest<PropuestaCreditoDto>;
