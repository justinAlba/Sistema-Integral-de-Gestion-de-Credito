using MediatR;
using SIGEC.API.Contracts.Catalogos;
using SIGEC.API.Contracts.DestinosCredito;

namespace SIGEC.API.CQRS.Commands.DestinosCredito;

public record CrearDestinoCreditoCommand(IReadOnlyList<string> RolesUsuario, CrearDestinoCreditoRequest Datos) : IRequest<DestinoCreditoDto>;

public record ActualizarDestinoCreditoCommand(int Id, IReadOnlyList<string> RolesUsuario, ActualizarDestinoCreditoRequest Datos) : IRequest<DestinoCreditoDto>;

public record CambiarEstadoDestinoCreditoCommand(int Id, bool Activo, IReadOnlyList<string> RolesUsuario) : IRequest<DestinoCreditoDto>;
