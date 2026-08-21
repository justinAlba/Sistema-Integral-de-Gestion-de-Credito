using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Catalogos;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.DestinosCredito;
using SIGEC.API.CQRS.Commands.DestinosCredito;
using SIGEC.API.CQRS.Queries.DestinosCredito;

namespace SIGEC.API.Controllers;

/// <summary>
/// Mantenimiento de Destino de crédito (finalidad del préstamo) — antes sólo se leía vía
/// <see cref="CatalogosController"/> (catálogo fijo de Fase 1); esto administra el catálogo
/// completo (alta, edición, activar/inactivar). Registrar un destino nuevo aquí lo deja
/// disponible para elegir en una solicitud y puntuando en la evaluación de inmediato — ver la
/// nota sobre <c>PuntajeDirecto</c> en <c>MotorScoring</c>.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/destinos-credito")]
public class DestinosCreditoController : ControllerBase
{
    private readonly IMediator _mediator;
    public DestinosCreditoController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DestinoCreditoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DestinoCreditoDto>>> Listar(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerDestinosCreditoAdminQuery(), ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DestinoCreditoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DestinoCreditoDto>> Obtener(int id, CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerDestinoCreditoPorIdQuery(id), ct));

    /// <summary>Alta de un destino de crédito. Requiere el permiso 'Destino.Administrar'.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(DestinoCreditoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DestinoCreditoDto>> Crear([FromBody] CrearDestinoCreditoRequest request, CancellationToken ct)
    {
        var creado = await _mediator.Send(new CrearDestinoCreditoCommand(RolesActuales(), request), ct);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    /// <summary>Edición de un destino de crédito. Requiere el permiso 'Destino.Administrar'.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DestinoCreditoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DestinoCreditoDto>> Actualizar(int id, [FromBody] ActualizarDestinoCreditoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new ActualizarDestinoCreditoCommand(id, RolesActuales(), request), ct));

    /// <summary>Activa o inactiva un destino sin eliminarlo. Requiere 'Destino.Administrar'.</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(DestinoCreditoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DestinoCreditoDto>> CambiarEstado(int id, [FromBody] CambiarEstadoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CambiarEstadoDestinoCreditoCommand(id, request.Activo, RolesActuales()), ct));

    private List<string> RolesActuales() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
