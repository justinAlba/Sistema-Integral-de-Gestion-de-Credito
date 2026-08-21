using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Propuestas;
using SIGEC.API.CQRS.Commands.Propuestas;

namespace SIGEC.API.Controllers;

/// <summary>
/// Etapa 6 del flujo — recomendación. Se dispara cuando la cuota solicitada excede la cuota
/// máxima soportable o el porcentaje de la evaluación queda bajo el umbral; despeja monto y
/// plazo desde la capacidad y confirma que la contrapropuesta sí cabe.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/solicitudes/{solicitudId:guid}/propuesta")]
public class PropuestasController : ControllerBase
{
    private readonly IMediator _mediator;

    public PropuestasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Genera la contrapropuesta. 400 si lo solicitado ya cabe y ya aprueba (no hace falta).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PropuestaCreditoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropuestaCreditoDto>> Generar(Guid solicitudId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new GenerarPropuestaCommand(solicitudId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    /// <summary>El analista responde: Acepto, MantuvoLoSolicitado, o AjustoAMano (con condiciones propias).</summary>
    [HttpPost("{propuestaId:guid}/responder")]
    [ProducesResponseType(typeof(PropuestaCreditoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropuestaCreditoDto>> Responder(
        Guid solicitudId, Guid propuestaId, [FromBody] ResponderPropuestaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ResponderPropuestaCommand(propuestaId, request), cancellationToken);
        return Ok(resultado);
    }
}
