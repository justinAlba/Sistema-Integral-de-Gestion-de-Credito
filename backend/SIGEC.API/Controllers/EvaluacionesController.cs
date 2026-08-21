using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Commands.Evaluaciones;
using SIGEC.API.CQRS.Queries.Evaluaciones;

namespace SIGEC.API.Controllers;

/// <summary>
/// Etapa 5 del flujo — el motor de scoring. Congela modelo y política al abrir, calcula los 14
/// indicadores del modelo semilla (grupos A-D) y decide banda + aprobación sobre el porcentaje
/// (obtenido/máximo aplicable), no sobre el puntaje absoluto.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/solicitudes/{solicitudId:guid}/evaluacion")]
public class EvaluacionesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EvaluacionesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Corre el motor y archiva el resultado. Requiere capacidad de pago (etapa 4) y buró
    /// (etapa 3) ya calculados para esta solicitud. Sólo el Criterio del Analista es manual.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(EvaluacionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EvaluacionDto>> Evaluar(
        Guid solicitudId, [FromBody] EvaluarSolicitudRequest request, CancellationToken cancellationToken)
    {
        var analistaId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var resultado = await _mediator.Send(new EvaluarSolicitudCommand(solicitudId, request, analistaId), cancellationToken);
        return CreatedAtAction(nameof(ObtenerUltima), new { solicitudId }, resultado);
    }

    /// <summary>Última evaluación archivada para esta solicitud.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(EvaluacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EvaluacionDto>> ObtenerUltima(Guid solicitudId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerEvaluacionPorSolicitudQuery(solicitudId), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>
    /// Sobrescribe el tramo de un indicador automático. Doble candado: el modelo debe permitirlo
    /// para esa variable y el usuario debe tener el permiso <c>Evaluacion.Sobrescribir</c>.
    /// </summary>
    [HttpPost("{evaluacionId:guid}/detalles/{detalleId:guid}/sobrescribir")]
    [ProducesResponseType(typeof(EvaluacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EvaluacionDto>> Sobrescribir(
        Guid solicitudId, Guid evaluacionId, Guid detalleId, [FromBody] SobrescribirDetalleRequest request, CancellationToken cancellationToken)
    {
        var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var resultado = await _mediator.Send(
            new SobrescribirDetalleCommand(evaluacionId, detalleId, request, usuarioId, roles), cancellationToken);
        return Ok(resultado);
    }
}
