using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Buro;
using SIGEC.API.CQRS.Commands.Buro;
using SIGEC.API.CQRS.Queries.Buro;

namespace SIGEC.API.Controllers;

/// <summary>
/// Buró de crédito simulado (Fase 4). El motor de capacidad/scoring (Fase 5-6) consume estos
/// datos crudos ya persistidos — esta capa no calcula indicadores, sólo consulta/reutiliza y
/// guarda el reporte. Ningún endpoint es público.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1")]
public class BuroController : ControllerBase
{
    private readonly IMediator _mediator;

    public BuroController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Consulta el buró del cliente titular de la solicitud. Si ya hay una consulta vigente
    /// (dentro de <c>PoliticaCredito.VigenciaBuroDias</c>, 30 por defecto) la reutiliza y
    /// devuelve <c>200</c>; si consulta de nuevo al proveedor, devuelve <c>201</c>.
    /// </summary>
    [HttpPost("solicitudes/{solicitudId:guid}/buro/consultar")]
    [ProducesResponseType(typeof(ConsultaBuroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ConsultaBuroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConsultaBuroDto>> Consultar(Guid solicitudId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ConsultarBuroCommand(solicitudId), cancellationToken);
        if (resultado.Reutilizada)
        {
            return Ok(resultado);
        }
        return CreatedAtAction(nameof(ObtenerPorId), new { consultaId = resultado.Id }, resultado);
    }

    /// <summary>Última consulta de buró de la solicitud, ya persistida — para refrescar la pantalla sin volver a consultar.</summary>
    [HttpGet("solicitudes/{solicitudId:guid}/buro")]
    [ProducesResponseType(typeof(ConsultaBuroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConsultaBuroDto>> ObtenerPorSolicitud(Guid solicitudId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerConsultaBuroPorSolicitudQuery(solicitudId), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Detalle completo de una consulta ya persistida: cuentas + vector de comportamiento.</summary>
    [HttpGet("buro/{consultaId:guid}")]
    [ProducesResponseType(typeof(ConsultaBuroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConsultaBuroDto>> ObtenerPorId(Guid consultaId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerConsultaBuroPorIdQuery(consultaId), cancellationToken);
        return Ok(resultado);
    }
}
