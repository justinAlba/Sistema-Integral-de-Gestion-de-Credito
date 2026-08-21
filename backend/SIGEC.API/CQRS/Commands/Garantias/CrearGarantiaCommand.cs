using MediatR;
using SIGEC.API.Contracts.Garantias;

namespace SIGEC.API.CQRS.Commands.Garantias;

public record CrearGarantiaCommand(Guid SolicitudId, CrearGarantiaRequest Datos) : IRequest<GarantiaDto>;
