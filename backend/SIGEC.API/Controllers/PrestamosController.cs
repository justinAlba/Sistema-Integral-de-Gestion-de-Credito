using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.Pagos;
using SIGEC.API.Contracts.Prestamos;
using SIGEC.API.CQRS.Commands.Pagos;
using SIGEC.API.CQRS.Commands.Prestamos;
using SIGEC.API.CQRS.Queries.Pagos;
using SIGEC.API.CQRS.Queries.Prestamos;
using SIGEC.API.Extensions;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Controllers;

/// <summary>
/// Etapa 9 del flujo — vida del préstamo y cierre del ciclo: cada pago a tiempo o cada atraso
/// de este préstamo alimenta el core financiero, que es el origen de dos indicadores de la
/// próxima solicitud del mismo socio (Cuotas Atrasadas Actualmente, Atrasos en Historial Interno).
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/prestamos")]
public class PrestamosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PrestamosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Listado paginado — alimenta el listado de Préstamos y la cola de Pagos y Cobranza.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PrestamoResumenDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PrestamoResumenDto>>> Listar(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? busqueda = null,
        [FromQuery] EstadoPrestamo? estado = null,
        [FromQuery] int? diasMoraMin = null,
        [FromQuery] int? diasMoraMax = null,
        [FromQuery] bool soloCarteraViva = false,
        CancellationToken cancellationToken = default)
    {
        var resultado = await _mediator.Send(
            new ListarPrestamosQuery(page, pageSize, busqueda, estado, diasMoraMin, diasMoraMax, soloCarteraViva),
            cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Agregado por tramo de mora de la cartera viva — panel de `PagosCobranzaListPage`.</summary>
    [HttpGet("resumen-mora")]
    [ProducesResponseType(typeof(IReadOnlyList<ResumenMoraDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ResumenMoraDto>>> ObtenerResumenMora(CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerResumenMoraQuery(), cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("{prestamoId:guid}")]
    [ProducesResponseType(typeof(PrestamoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PrestamoDetalleDto>> Obtener(Guid prestamoId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerPrestamoQuery(prestamoId), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Aplica el pago FIFO: la cuota más antigua sin saldar primero, mora antes que capital nuevo.</summary>
    [HttpPost("{prestamoId:guid}/pagos")]
    [ProducesResponseType(typeof(PagoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagoDto>> RegistrarPago(
        Guid prestamoId, [FromBody] RegistrarPagoRequest request, CancellationToken cancellationToken)
    {
        if (User.ObtenerUsuarioId() is not { } usuarioId)
        {
            return Unauthorized();
        }
        var resultado = await _mediator.Send(new RegistrarPagoCommand(prestamoId, request, usuarioId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    /// <summary>Lista los débitos automáticos configurados sobre el préstamo (nómina o cuenta bancaria).</summary>
    [HttpGet("{prestamoId:guid}/descuentos-automaticos")]
    [ProducesResponseType(typeof(IReadOnlyList<DescuentoAutomaticoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DescuentoAutomaticoDto>>> ListarDescuentosAutomaticos(
        Guid prestamoId, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ListarDescuentosAutomaticosQuery(prestamoId), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Configura un nuevo débito automático (no reemplaza los existentes — pueden coexistir).</summary>
    [HttpPost("{prestamoId:guid}/descuentos-automaticos")]
    [ProducesResponseType(typeof(DescuentoAutomaticoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DescuentoAutomaticoDto>> CrearDescuentoAutomatico(
        Guid prestamoId, [FromBody] CrearDescuentoAutomaticoRequest request, CancellationToken cancellationToken)
    {
        if (User.ObtenerUsuarioId() is not { } usuarioId)
        {
            return Unauthorized();
        }
        var resultado = await _mediator.Send(new CrearDescuentoAutomaticoCommand(prestamoId, request, usuarioId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    /// <summary>Desactiva un débito automático (no lo borra — queda para consulta histórica).</summary>
    [HttpPut("{prestamoId:guid}/descuentos-automaticos/{descuentoId:guid}/desactivar")]
    [ProducesResponseType(typeof(DescuentoAutomaticoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DescuentoAutomaticoDto>> DesactivarDescuentoAutomatico(
        Guid prestamoId, Guid descuentoId, CancellationToken cancellationToken)
    {
        if (User.ObtenerUsuarioId() is not { } usuarioId)
        {
            return Unauthorized();
        }
        var resultado = await _mediator.Send(new DesactivarDescuentoAutomaticoCommand(prestamoId, descuentoId, usuarioId), cancellationToken);
        return Ok(resultado);
    }
}
