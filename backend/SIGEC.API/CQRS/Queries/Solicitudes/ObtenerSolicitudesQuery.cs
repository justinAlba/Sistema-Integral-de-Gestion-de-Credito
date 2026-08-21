using MediatR;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.Domain.Enums;

namespace SIGEC.API.CQRS.Queries.Solicitudes;

/// <summary>`Busqueda` matea número de solicitud, nombre/apellido y cédula/RNC del cliente titular.</summary>
public record ObtenerSolicitudesQuery(
    int Page = 1,
    int PageSize = 20,
    EstadoSolicitud? Estado = null,
    Guid? ClienteId = null,
    string? Busqueda = null
) : IRequest<PagedResult<SolicitudListItemDto>>;
