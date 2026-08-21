using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Clientes;
using SIGEC.API.Contracts.Common;
using SIGEC.API.CQRS.Commands.Clientes;
using SIGEC.API.CQRS.Queries.Clientes;
using SIGEC.API.Extensions;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Listado paginado de clientes, con búsqueda por nombre/documento y filtro por estado.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ClienteListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ClienteListItemDto>>> ObtenerClientes(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? busqueda = null,
        [FromQuery] EstadoCliente? estado = null,
        CancellationToken cancellationToken = default)
    {
        var resultado = await _mediator.Send(
            new ObtenerClientesQuery(page, pageSize, busqueda, estado), cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Expediente completo de un cliente.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var cliente = await _mediator.Send(new ObtenerClientePorIdQuery(id), cancellationToken);
        return Ok(cliente);
    }

    /// <summary>Crea un nuevo cliente (expediente KYC completo).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteDto>> Crear(
        [FromBody] CrearClienteRequest request, CancellationToken cancellationToken)
    {
        var cliente = await _mediator.Send(new CrearClienteCommand(request), cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cliente.Id }, cliente);
    }

    /// <summary>Actualiza el expediente de un cliente existente (incluye cambios de Estado).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteDto>> Actualizar(
        Guid id, [FromBody] ActualizarClienteRequest request, CancellationToken cancellationToken)
    {
        var cliente = await _mediator.Send(new ActualizarClienteCommand(id, request), cancellationToken);
        return Ok(cliente);
    }

    /// <summary>
    /// Marca/desmarca AML — endpoint dedicado, requiere el permiso Cliente.MarcarSospechoso.
    /// Es el único endpoint de este controller que exige autenticación explícita: necesita el
    /// usuario real para la auditoría, a diferencia del resto (alta/edición de expediente), que
    /// hoy no la exige.
    /// </summary>
    [Authorize]
    [HttpPut("{id:guid}/sospechoso")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> MarcarSospechoso(
        Guid id, [FromBody] MarcarSospechosoRequest request, CancellationToken cancellationToken)
    {
        if (User.ObtenerUsuarioId() is not { } usuarioId)
        {
            return Unauthorized();
        }
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var cliente = await _mediator.Send(new MarcarSospechosoCommand(id, request, usuarioId, roles), cancellationToken);
        return Ok(cliente);
    }

    /// <summary>Historial de auditoría del cliente (marcas AML y futuros cambios de campo — Fase 16).</summary>
    [HttpGet("{id:guid}/historial")]
    [ProducesResponseType(typeof(IReadOnlyList<HistorialCambioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<HistorialCambioDto>>> ObtenerHistorial(
        Guid id, CancellationToken cancellationToken)
    {
        var resultado = await _mediator.Send(new ObtenerHistorialClienteQuery(id), cancellationToken);
        return Ok(resultado);
    }
}
