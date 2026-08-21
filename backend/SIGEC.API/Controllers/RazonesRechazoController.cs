using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.RazonesRechazo;
using SIGEC.API.CQRS.Commands.RazonesRechazo;
using SIGEC.API.CQRS.Queries.RazonesRechazo;

namespace SIGEC.API.Controllers;

/// <summary>
/// Catálogo configurable de razones de rechazo (Fase 12 — Recomendación). A diferencia de
/// <see cref="CatalogosController"/>, éste admite alta y baja desde la UI: el usuario decide
/// qué razones existen, sin necesidad de una migración. Ver <see cref="SolicitudesController.Rechazar"/>,
/// que referencia <c>RazonRechazoId</c> al decidir el rechazo.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/razones-rechazo")]
public class RazonesRechazoController : ControllerBase
{
    private readonly IMediator _mediator;

    public RazonesRechazoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RazonRechazoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RazonRechazoDto>>> Listar(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerRazonesRechazoQuery(), ct));

    /// <summary>Alta de una razón. Requiere el permiso de negocio 'Evaluacion.Decidir'.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(RazonRechazoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RazonRechazoDto>> Crear([FromBody] CrearRazonRechazoRequest request, CancellationToken ct)
    {
        var creada = await _mediator.Send(new CrearRazonRechazoCommand(RolesActuales(), request), ct);
        return StatusCode(StatusCodes.Status201Created, creada);
    }

    /// <summary>Activa o inactiva una razón sin eliminarla. Requiere el permiso de negocio 'Evaluacion.Decidir'.</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(RazonRechazoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RazonRechazoDto>> CambiarEstado(
        int id, [FromBody] CambiarEstadoRazonRechazoRequest request, CancellationToken ct)
    {
        var actualizada = await _mediator.Send(new CambiarEstadoRazonRechazoCommand(id, request.Activo, RolesActuales()), ct);
        return Ok(actualizada);
    }

    /// <summary>Baja de una razón. Requiere el permiso de negocio 'Evaluacion.Decidir'; falla si está en uso.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Eliminar(int id, CancellationToken ct)
    {
        await _mediator.Send(new EliminarRazonRechazoCommand(id, RolesActuales()), ct);
        return NoContent();
    }

    private List<string> RolesActuales() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
