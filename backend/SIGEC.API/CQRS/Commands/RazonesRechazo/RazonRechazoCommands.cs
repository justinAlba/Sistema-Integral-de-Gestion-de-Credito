using MediatR;
using SIGEC.API.Contracts.RazonesRechazo;

namespace SIGEC.API.CQRS.Commands.RazonesRechazo;

public record CrearRazonRechazoCommand(IReadOnlyList<string> RolesUsuario, CrearRazonRechazoRequest Datos)
    : IRequest<RazonRechazoDto>;

public record EliminarRazonRechazoCommand(int Id, IReadOnlyList<string> RolesUsuario) : IRequest;

/// <summary>Activa/inactiva una razón sin eliminarla — una razón inactiva desaparece del modal de
/// rechazo pero se conserva para no romper el historial de solicitudes que ya la referencian.</summary>
public record CambiarEstadoRazonRechazoCommand(int Id, bool Activo, IReadOnlyList<string> RolesUsuario)
    : IRequest<RazonRechazoDto>;
