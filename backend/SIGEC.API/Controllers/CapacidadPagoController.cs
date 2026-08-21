using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Capacidad;
using SIGEC.API.CQRS.Commands.Capacidad;
using SIGEC.API.CQRS.Queries.Capacidad;

namespace SIGEC.API.Controllers;

/// <summary>
/// Etapa 4 del flujo — capacidad de pago (Fase 5). Calcula y archiva cuánto puede pagar el
/// socio: cuota/ingresos, los dos topes de política (ratio y capacidad residual — manda el
/// menor) y el reintegro si el destino permite consolidar. No decide aprobado/rechazado — eso
/// es el motor de scoring (Fase 6); esta capa sólo responde "¿le alcanza?".
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/solicitudes/{solicitudId:guid}/capacidad")]
public class CapacidadPagoController : ControllerBase
{
    private readonly IMediator _mediator;

    public CapacidadPagoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Calcula y archiva la capacidad de pago con las condiciones y relacionados actuales de
    /// la solicitud. Requiere condiciones solicitadas, un titular con ingreso, y una consulta
    /// de buró vigente PROPIA de esta solicitud (etapa 3 primero).
    /// </summary>
    [HttpPost("calcular")]
    [ProducesResponseType(typeof(CapacidadPagoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CapacidadPagoDto>> Calcular(
        Guid solicitudId, [FromBody] CalcularCapacidadPagoRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new CalcularCapacidadPagoCommand(solicitudId, request), cancellationToken);
        return CreatedAtAction(nameof(ObtenerUltimo), new { solicitudId }, resultado);
    }

    /// <summary>Último cálculo archivado para esta solicitud.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(CapacidadPagoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CapacidadPagoDto>> ObtenerUltimo(Guid solicitudId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerCapacidadPagoPorSolicitudQuery(solicitudId), cancellationToken);
        return Ok(resultado);
    }
}
