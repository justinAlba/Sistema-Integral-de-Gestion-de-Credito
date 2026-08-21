using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Buro;
using SIGEC.API.CQRS.Commands.Buro;

namespace SIGEC.API.Controllers;

/// <summary>
/// Consentimientos de buró (Ley 172-13). Mínimo necesario para la Fase 4: sin un
/// <c>ConsentimientoBuro</c> vigente y no revocado, <c>BuroController.Consultar</c> rechaza
/// la consulta con <see cref="SIGEC.Domain.Exceptions.ConsentimientoBuroFaltanteException"/>.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/consentimientos-buro")]
public class ConsentimientosBuroController : ControllerBase
{
    private readonly IMediator _mediator;

    public ConsentimientosBuroController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Otorga el consentimiento del cliente para consultar su buró en el marco de una solicitud.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ConsentimientoBuroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConsentimientoBuroDto>> Crear(
        [FromBody] CrearConsentimientoBuroRequest request, CancellationToken cancellationToken)
    {
        var consentimiento = await _mediator.Send(new CrearConsentimientoBuroCommand(request), cancellationToken);
        return CreatedAtAction(nameof(Crear), new { id = consentimiento.Id }, consentimiento);
    }
}
