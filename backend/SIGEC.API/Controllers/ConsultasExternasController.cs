using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.ConsultasExternas;
using SIGEC.API.Contracts.Identidad;
using SIGEC.API.CQRS.Commands.ConsultasExternas;
using SIGEC.API.CQRS.Commands.Identidad;
using SIGEC.API.CQRS.Queries.ConsultasExternas;
using SIGEC.API.Extensions;

namespace SIGEC.API.Controllers;

/// <summary>
/// Módulo de Consultas Externas: buró (simulado) y JCE (stub) por cédula, sin necesidad de
/// abrir/trabajar una solicitud — para que un analista busque a una persona de forma
/// exploratoria. La conexión real (DataCrédito / JCE) no existe todavía; el contrato
/// (<see cref="Domain.Interfaces.IProveedorBuro"/>, <see cref="Domain.Interfaces.IValidadorIdentidadJce"/>)
/// queda establecido para reemplazar la implementación simulada sin tocar este controlador
/// (ver docs/PLAN-Motor-Capacidad-Pago.md §§ 4 y 7). El buró atado al flujo de solicitud sigue
/// viviendo en <see cref="BuroController"/>; éste es su equivalente standalone.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/consultas-externas")]
public class ConsultasExternasController : ControllerBase
{
    private readonly IMediator _mediator;

    public ConsultasExternasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Consulta (o reutiliza, si hay una vigente dentro de los últimos 30 días) el buró de una
    /// cédula. No exige solicitud ni consentimiento — es una búsqueda exploratoria, no el paso
    /// que alimenta el motor de capacidad de pago.
    /// </summary>
    [HttpPost("buro")]
    [ProducesResponseType(typeof(ConsultaExternaBuroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ConsultaExternaBuroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConsultaExternaBuroDto>> ConsultarBuro(
        [FromBody] ConsultarBuroExternoRequest request, CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerUsuarioId();
        var resultado = await _mediator.Send(new ConsultarBuroExternoCommand(request, usuarioId), cancellationToken);
        if (resultado.Reutilizada)
        {
            return Ok(resultado);
        }
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    /// <summary>Histórico completo de consultas de buró standalone para una cédula (los 30 días de vigencia no lo vacían, sólo dejan de reutilizarse).</summary>
    [HttpGet("buro/{numeroCedula}/historial")]
    [ProducesResponseType(typeof(List<ConsultaExternaBuroDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ConsultaExternaBuroDto>>> HistorialBuro(string numeroCedula, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerHistorialBuroExternoQuery(numeroCedula), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>
    /// Valida una cédula contra la JCE (stub). Es un proxy directo del mismo comando que expone
    /// <see cref="IdentidadController"/> — vive también aquí para que ambas consultas externas
    /// (buró y JCE) queden bajo una sola ruta de módulo.
    /// </summary>
    [HttpPost("jce")]
    [ProducesResponseType(typeof(ValidacionCedulaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValidacionCedulaDto>> ConsultarJce([FromBody] ValidarCedulaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ValidarCedulaCommand(request), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }
}
