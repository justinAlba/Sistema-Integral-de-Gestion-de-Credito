using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.Productos;
using SIGEC.API.CQRS.Commands.Productos;
using SIGEC.API.CQRS.Queries.Productos;

namespace SIGEC.API.Controllers;

/// <summary>
/// Mantenimiento de Producto de crédito — antes sólo se leía vía CatalogosController (catálogo
/// fijo de Fase 2); esto administra el catálogo completo (alta, edición, activar/inactivar) y su
/// predefinición de cargos/seguros. Ver docs/PLAN-Productos-Cargos-Roles.md.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/productos")]
public class ProductosController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProductosController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> Listar(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerProductosQuery(), ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> Obtener(int id, CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerProductoPorIdQuery(id), ct));

    /// <summary>Alta de un producto de crédito. Requiere el permiso 'Producto.Administrar'.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductoDto>> Crear([FromBody] CrearProductoRequest request, CancellationToken ct)
    {
        var creado = await _mediator.Send(new CrearProductoCommand(RolesActuales(), request), ct);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    /// <summary>Edición de un producto de crédito. Requiere el permiso 'Producto.Administrar'.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductoDto>> Actualizar(int id, [FromBody] ActualizarProductoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new ActualizarProductoCommand(id, RolesActuales(), request), ct));

    /// <summary>Activa o inactiva un producto sin eliminarlo. Requiere 'Producto.Administrar'.</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> CambiarEstado(int id, [FromBody] CambiarEstadoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CambiarEstadoProductoCommand(id, request.Activo, RolesActuales()), ct));

    /// <summary>Reemplaza el set completo de cargos/seguros predefinidos del producto (ver
    /// docs/PLAN-Productos-Cargos-Roles.md §2). Requiere 'Producto.Administrar'.</summary>
    [HttpPut("{id:int}/cargos-seguros")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> ActualizarCargosSeguros(
        int id, [FromBody] ActualizarCargosSegurosProductoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new ActualizarCargosSegurosProductoCommand(id, request.Items, RolesActuales()), ct));

    private List<string> RolesActuales() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
