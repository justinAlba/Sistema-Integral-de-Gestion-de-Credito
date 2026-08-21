using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Identidad;
using SIGEC.API.CQRS.Commands.Identidad;

namespace SIGEC.API.Controllers;

/// <summary>
/// Fase 10 — validación de identidad. El validador local del dígito verificador (módulo 10) es
/// matemática pura y bloqueante; la consulta a la JCE es un stub (contrato listo, integración
/// real pendiente, docs/PLAN-Motor-Capacidad-Pago.md § 7). Cada intento queda auditado, exitoso
/// o no.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/identidad")]
public class IdentidadController : ControllerBase
{
    private readonly IMediator _mediator;

    public IdentidadController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>400 <c>CedulaInvalidaException</c> si el dígito verificador no cuadra — antes de tocar la JCE.</summary>
    [HttpPost("validar-cedula")]
    [ProducesResponseType(typeof(ValidacionCedulaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValidacionCedulaDto>> ValidarCedula([FromBody] ValidarCedulaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ValidarCedulaCommand(request), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }
}
