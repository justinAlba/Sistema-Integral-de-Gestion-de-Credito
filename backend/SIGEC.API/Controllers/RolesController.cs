using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Roles;
using SIGEC.API.CQRS.Commands.Roles;
using SIGEC.API.CQRS.Queries.Roles;

namespace SIGEC.API.Controllers;

/// <summary>
/// Fase 14 — Usuarios y roles, ampliada en docs/PLAN-Productos-Cargos-Roles.md §3: Permisos
/// sigue siendo un catálogo fijo (sólo el código sabe verificarlos), pero Roles ya admite alta y
/// baja lógica desde la UI — un rol es sólo una etiqueta con nombre y set de permisos.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1")]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("roles")]
    [ProducesResponseType(typeof(IReadOnlyList<RolDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RolDto>>> ListarRoles(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerRolesQuery(), ct));

    [HttpGet("permisos")]
    [ProducesResponseType(typeof(IReadOnlyList<PermisoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PermisoDto>>> ListarPermisos(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerPermisosQuery(), ct));

    /// <summary>Reemplaza el set completo de permisos de un rol.</summary>
    [HttpPut("roles/{id:int}/permisos")]
    [ProducesResponseType(typeof(RolDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RolDto>> ActualizarPermisos(int id, [FromBody] ActualizarPermisosRolRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new ActualizarPermisosRolCommand(id, request.PermisosIds, RolesActuales()), ct));

    /// <summary>Alta de un rol operativo nuevo. Requiere el permiso 'Rol.Administrar'.</summary>
    [HttpPost("roles")]
    [ProducesResponseType(typeof(RolDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RolDto>> Crear([FromBody] CrearRolRequest request, CancellationToken ct)
    {
        var creado = await _mediator.Send(new CrearRolCommand(RolesActuales(), request), ct);
        return StatusCode(StatusCodes.Status201Created, creado);
    }

    /// <summary>Activa o inactiva un rol sin eliminarlo. Requiere el permiso 'Rol.Administrar'.</summary>
    [HttpPatch("roles/{id:int}/estado")]
    [ProducesResponseType(typeof(RolDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RolDto>> CambiarEstado(int id, [FromBody] CambiarEstadoRolRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CambiarEstadoRolCommand(id, request.Activo, RolesActuales()), ct));

    private List<string> RolesActuales() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
