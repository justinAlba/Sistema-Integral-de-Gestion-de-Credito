using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Politicas;
using SIGEC.API.CQRS.Commands.Politicas;
using SIGEC.API.CQRS.Queries.Politicas;

namespace SIGEC.API.Controllers;

/// <summary>
/// Política de crédito vigente — los topes y umbrales contra los que se juzga capacidad de pago
/// y evaluación (Fase 12: antes sólo vivía en la base, sin pantalla ni endpoint). "Editar" crea
/// una versión nueva y archiva la anterior; ninguna evaluación ya congelada cambia con esto.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/politica-credito")]
public class PoliticaCreditoController : ControllerBase
{
    private readonly IMediator _mediator;

    public PoliticaCreditoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("vigente")]
    [ProducesResponseType(typeof(PoliticaCreditoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PoliticaCreditoDto>> ObtenerVigente(CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerPoliticaVigenteQuery(), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Todas las versiones, más reciente primero.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PoliticaCreditoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PoliticaCreditoDto>>> ObtenerHistorial(CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerHistorialPoliticasQuery(), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Crea una nueva versión vigente. Requiere el permiso <c>Politica.Configurar</c>.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PoliticaCreditoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PoliticaCreditoDto>> CrearVersion(
        [FromBody] CrearVersionPoliticaCreditoRequest request, CancellationToken cancellationToken)
    {
        var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var resultado = await _mediator.Send(new CrearVersionPoliticaCreditoCommand(request, usuarioId, roles), cancellationToken);
        return CreatedAtAction(nameof(ObtenerVigente), resultado);
    }
}
