using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Commands.ModeloScoring;
using SIGEC.API.CQRS.Queries.ModeloScoring;

namespace SIGEC.API.Controllers;

/// <summary>
/// Modelo de scoring — grupos, variables, tramos y bandas de riesgo. "Editar" crea una versión
/// nueva y archiva la vigente (mismo patrón que <c>PoliticaCreditoController</c>); ninguna
/// evaluación ya congelada cambia con esto porque cada <c>Evaluacion</c> guarda su propio
/// snapshot y el número de versión del modelo que usó.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/modelo-scoring")]
public class ModeloScoringController : ControllerBase
{
    private readonly IMediator _mediator;

    public ModeloScoringController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("vigente")]
    [ProducesResponseType(typeof(ModeloScoringDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModeloScoringDto>> ObtenerVigente(CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerModeloVigenteQuery(), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Todas las versiones, más reciente primero — sin el árbol completo.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ModeloScoringResumenDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ModeloScoringResumenDto>>> ObtenerHistorial(CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerHistorialModelosQuery(), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Detalle completo de una versión específica (histórico o vigente).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ModeloScoringDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModeloScoringDto>> ObtenerVersion(Guid id, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerVersionModeloQuery(id), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>
    /// Crea una nueva versión vigente a partir de la actual. Requiere el permiso
    /// <c>Modelo.Configurar</c>. No se pueden agregar/quitar grupos ni variables — sólo tunear
    /// pesos, descripciones, candado de sobrescritura, tramos y bandas de riesgo.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ModeloScoringDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ModeloScoringDto>> CrearVersion(
        [FromBody] CrearVersionModeloScoringRequest request, CancellationToken cancellationToken)
    {
        var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var resultado = await _mediator.Send(new CrearVersionModeloScoringCommand(request, usuarioId, roles), cancellationToken);
        return CreatedAtAction(nameof(ObtenerVigente), resultado);
    }
}
