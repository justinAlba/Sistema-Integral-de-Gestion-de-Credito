using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Garantias;
using SIGEC.API.CQRS.Commands.Garantias;

namespace SIGEC.API.Controllers;

/// <summary>Etapa 8 del flujo — garantía y las cuatro validaciones bloqueantes previas al desembolso.</summary>
[Authorize]
[ApiController]
[Route("api/v1/solicitudes/{solicitudId:guid}/garantias")]
public class GarantiasController : ControllerBase
{
    private readonly IMediator _mediator;

    public GarantiasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(GarantiaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GarantiaDto>> Crear(Guid solicitudId, [FromBody] CrearGarantiaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new CrearGarantiaCommand(solicitudId, request), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    /// <summary>Existe, tasación vigente, cubre el monto, documentación completa — las cuatro compuertas.</summary>
    [HttpPost("{garantiaId:guid}/validar")]
    [ProducesResponseType(typeof(ValidacionGarantiaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValidacionGarantiaDto>> Validar(
        Guid solicitudId, Guid garantiaId, [FromBody] ValidarGarantiaRequest request, CancellationToken cancellationToken)
    {
        var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var resultado = await _mediator.Send(new ValidarGarantiaCommand(solicitudId, garantiaId, request, usuarioId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }
}
