using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Commands.Solicitudes;
using SIGEC.API.CQRS.Queries.Solicitudes;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Controllers;

/// <summary>
/// CRUD y transiciones de estado de las solicitudes de crédito (Fase 3). Ningún endpoint es
/// público — igual que Catalogos en Fase 2 — y sólo Aceptar/Rechazar exigen además el permiso
/// de negocio 'Evaluacion.Decidir'. La evaluación de capacidad de pago en sí (motor de scoring)
/// no es parte de este controller: eso es Fase 4-8.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SolicitudesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Listado paginado de solicitudes, filtrable por estado y por cliente.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<SolicitudListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<SolicitudListItemDto>>> ObtenerSolicitudes(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] EstadoSolicitud? estado = null,
        [FromQuery] Guid? clienteId = null,
        [FromQuery] string? busqueda = null,
        CancellationToken cancellationToken = default)
    {
        var resultado = await _mediator.Send(
            new ObtenerSolicitudesQuery(page, pageSize, estado, clienteId, busqueda), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Detalle completo de una solicitud: condiciones, relacionados y garantías.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SolicitudDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var solicitud = await _mediator.Send(new ObtenerSolicitudPorIdQuery(id), cancellationToken);
        return Ok(solicitud);
    }

    /// <summary>Crea una solicitud (Temporal si viene incompleta, Creada si viene completa).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SolicitudDto>> Crear(
        [FromBody] CrearSolicitudRequest request, CancellationToken cancellationToken)
    {
        var solicitud = await _mediator.Send(new CrearSolicitudCommand(request), cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = solicitud.Id }, solicitud);
    }

    /// <summary>
    /// Actualiza una solicitud mientras está en Temporal, Creada, EnProceso o Analisis (hasta
    /// antes de Aceptar/Rechazar). Reemplazo completo de condiciones, relacionados y garantías.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SolicitudDto>> Actualizar(
        Guid id, [FromBody] ActualizarSolicitudRequest request, CancellationToken cancellationToken)
    {
        var solicitud = await _mediator.Send(new ActualizarSolicitudCommand(id, request), cancellationToken);
        return Ok(solicitud);
    }

    /// <summary>
    /// Ajusta quiénes computan ingreso con la solicitud ya en evaluación (EnProceso/Analisis),
    /// sin reabrir el resto de la solicitud. Marca la solicitud como modificada: la capacidad
    /// de pago y la evaluación ya calculadas quedan desactualizadas y conviene recalcularlas.
    /// </summary>
    [HttpPatch("{id:guid}/relacionados/computa-ingreso")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SolicitudDto>> ActualizarComputaIngreso(
        Guid id, [FromBody] ActualizarComputaIngresoRequest request, CancellationToken cancellationToken)
    {
        var solicitud = await _mediator.Send(new ActualizarComputaIngresoCommand(id, request), cancellationToken);
        return Ok(solicitud);
    }

    /// <summary>Transición Creada → EnProceso.</summary>
    [HttpPost("{id:guid}/iniciar-proceso")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SolicitudDto>> IniciarProceso(Guid id, CancellationToken cancellationToken)
    {
        var solicitud = await _mediator.Send(new IniciarProcesoSolicitudCommand(id), cancellationToken);
        return Ok(solicitud);
    }

    /// <summary>Transición a Aceptada. Requiere el permiso de negocio 'Evaluacion.Decidir'.</summary>
    [HttpPost("{id:guid}/aceptar")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SolicitudDto>> Aceptar(Guid id, CancellationToken cancellationToken)
    {
        var solicitud = await _mediator.Send(
            new AceptarSolicitudCommand(id, UsuarioIdActual(), RolesActuales()), cancellationToken);
        return Ok(solicitud);
    }

    /// <summary>Transición a Rechazada. Requiere el permiso de negocio 'Evaluacion.Decidir' y un motivo.</summary>
    [HttpPost("{id:guid}/rechazar")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SolicitudDto>> Rechazar(
        Guid id, [FromBody] RechazarSolicitudRequest request, CancellationToken cancellationToken)
    {
        var solicitud = await _mediator.Send(
            new RechazarSolicitudCommand(id, UsuarioIdActual(), RolesActuales(), request), cancellationToken);
        return Ok(solicitud);
    }

    // No hay endpoint "poner-en-espera": EstadoSolicitud no tiene un valor EnEspera
    // (ver Temporal, Creada, EnProceso, Analisis, Aceptada, Rechazada, Desembolsada).
    // No se inventó un valor de enum para esto — queda documentado en el reporte de Fase 3.

    private Guid? UsuarioIdActual()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(valor, out var id) ? id : null;
    }

    private List<string> RolesActuales() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
