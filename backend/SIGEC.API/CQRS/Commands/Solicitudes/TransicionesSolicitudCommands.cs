using MediatR;
using SIGEC.API.Contracts.Solicitudes;

namespace SIGEC.API.CQRS.Commands.Solicitudes;

/// <summary>Transición Creada → EnProceso.</summary>
public record IniciarProcesoSolicitudCommand(Guid Id) : IRequest<SolicitudDto>;

/// <summary>
/// Transición a Aceptada. Requiere que alguno de los roles del usuario tenga el
/// permiso de negocio 'Evaluacion.Decidir' (reutilizado del catálogo sembrado en Fase 2:
/// "Decidir sobre una solicitud" — no se creó un permiso nuevo, ver notas de Fase 3).
/// </summary>
public record AceptarSolicitudCommand(Guid Id, Guid? UsuarioDecisionId, IReadOnlyList<string> RolesUsuario)
    : IRequest<SolicitudDto>;

/// <summary>Transición a Rechazada. Mismo permiso que Aceptar, más el motivo obligatorio.</summary>
public record RechazarSolicitudCommand(
    Guid Id, Guid? UsuarioDecisionId, IReadOnlyList<string> RolesUsuario, RechazarSolicitudRequest Datos)
    : IRequest<SolicitudDto>;
