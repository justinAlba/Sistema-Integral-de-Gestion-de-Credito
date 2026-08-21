using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Desembolsos;
using SIGEC.API.CQRS.Commands.Desembolsos;

namespace SIGEC.API.Controllers;

/// <summary>
/// Etapa 8 del flujo — formalización y desembolso. Cuatro validaciones bloqueantes: solicitud
/// Aceptada, garantía válida (si el producto la exige), buró no vencido, condición a desembolsar
/// definida. Nace el <c>Prestamo</c> con su tabla de amortización definitiva.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/solicitudes/{solicitudId:guid}/desembolso")]
public class DesembolsosController : ControllerBase
{
    private readonly IMediator _mediator;

    public DesembolsosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PrestamoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PrestamoDto>> Desembolsar(
        Guid solicitudId, [FromBody] DesembolsarSolicitudRequest request, CancellationToken cancellationToken)
    {
        var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var resultado = await _mediator.Send(new DesembolsarSolicitudCommand(solicitudId, request, usuarioId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }
}
