using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Usuarios;
using SIGEC.API.CQRS.Commands.Usuarios;
using SIGEC.API.CQRS.Queries.Usuarios;

namespace SIGEC.API.Controllers;

/// <summary>
/// Fase 14 — Usuarios y roles. Alta/edición de empleados que operan el sistema, activación,
/// reseteo de contraseña y asignación de roles. Todas las operaciones exigen el permiso de negocio
/// 'Usuarios.Administrar' (verificado en el handler, igual patrón que <see cref="RazonesRechazoController"/>).
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsuariosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> Listar(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerUsuariosQuery(), ct));

    [HttpPost]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Crear([FromBody] CrearUsuarioRequest request, CancellationToken ct)
    {
        var creado = await _mediator.Send(new CrearUsuarioCommand(RolesActuales(), request), ct);
        return StatusCode(StatusCodes.Status201Created, creado);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Actualizar(Guid id, [FromBody] ActualizarUsuarioRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new ActualizarUsuarioCommand(id, RolesActuales(), request), ct));

    /// <summary>Activa o desactiva un usuario. Un usuario inactivo no puede iniciar sesión (ver LoginHandler).</summary>
    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> CambiarEstado(Guid id, [FromBody] CambiarEstadoUsuarioRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CambiarEstadoUsuarioCommand(id, request.Activo, RolesActuales()), ct));

    /// <summary>Reseteo administrativo de contraseña — no exige la contraseña anterior.</summary>
    [HttpPost("{id:guid}/resetear-contrasena")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> ResetearContrasena(Guid id, [FromBody] ResetearContrasenaRequest request, CancellationToken ct)
    {
        await _mediator.Send(new ResetearContrasenaCommand(id, request.ContrasenaNueva, RolesActuales()), ct);
        return NoContent();
    }

    /// <summary>Reemplaza el set completo de roles asignados al usuario.</summary>
    [HttpPut("{id:guid}/roles")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> AsignarRoles(Guid id, [FromBody] AsignarRolesUsuarioRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new AsignarRolesUsuarioCommand(id, request.RolesIds, RolesActuales()), ct));

    private List<string> RolesActuales() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
