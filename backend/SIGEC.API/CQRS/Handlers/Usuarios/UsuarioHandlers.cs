using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Usuarios;
using SIGEC.API.CQRS.Commands.Usuarios;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.API.CQRS.Queries.Usuarios;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Usuarios;

/// <summary>Fase 14 — Usuarios y roles. Todas las operaciones exigen el permiso de negocio
/// 'Usuarios.Administrar', verificado contra RolesPermisos igual que en RazonesRechazo/PoliticaCredito.</summary>
internal static class PermisoUsuarios
{
    public const string Codigo = "Usuarios.Administrar";
}

public class ObtenerUsuariosHandler : IRequestHandler<ObtenerUsuariosQuery, IReadOnlyList<UsuarioDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerUsuariosHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<UsuarioDto>> Handle(ObtenerUsuariosQuery request, CancellationToken ct) =>
        await _db.Usuarios.AsNoTracking()
            .Include(u => u.UsuariosRoles).ThenInclude(ur => ur.Rol)
            .OrderBy(u => u.NombreUsuario)
            .Select(u => u.ToDto())
            .ToListAsync(ct);
}

public class CrearUsuarioHandler : IRequestHandler<CrearUsuarioCommand, UsuarioDto>
{
    private readonly SigecDbContext _db;
    public CrearUsuarioHandler(SigecDbContext db) => _db = db;

    public async Task<UsuarioDto> Handle(CrearUsuarioCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoUsuarios.Codigo, ct);

        var datos = request.Datos;
        var nombreUsuario = datos.NombreUsuario.Trim();
        var email = datos.Email.Trim();
        var codigoEmpleado = datos.CodigoEmpleado.Trim();

        if (await _db.Usuarios.AnyAsync(u => u.NombreUsuario == nombreUsuario, ct))
        {
            throw new UsuarioDuplicadoException("nombre de usuario", nombreUsuario);
        }
        if (await _db.Usuarios.AnyAsync(u => u.Email == email, ct))
        {
            throw new UsuarioDuplicadoException("email", email);
        }
        if (await _db.Usuarios.AnyAsync(u => u.CodigoEmpleado == codigoEmpleado, ct))
        {
            throw new UsuarioDuplicadoException("código de empleado", codigoEmpleado);
        }

        var rolesIds = datos.RolesIds.Distinct().ToList();
        if (rolesIds.Count > 0)
        {
            var existentes = await _db.Roles.Where(r => rolesIds.Contains(r.Id)).Select(r => r.Id).ToListAsync(ct);
            var faltante = rolesIds.FirstOrDefault(id => !existentes.Contains(id));
            if (faltante != 0)
            {
                throw new RolInexistenteException(faltante);
            }
        }

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            NombreUsuario = nombreUsuario,
            HashContrasena = BCrypt.Net.BCrypt.HashPassword(datos.Contrasena, workFactor: 11),
            Nombres = datos.Nombres.Trim(),
            Apellidos = datos.Apellidos.Trim(),
            Email = email,
            CodigoEmpleado = codigoEmpleado,
            Activo = true,
        };
        usuario.UsuariosRoles = rolesIds.Select(rolId => new UsuarioRol { UsuarioId = usuario.Id, RolId = rolId }).ToList();

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync(ct);

        return await Recargar(_db, usuario.Id, ct);
    }

    internal static async Task<UsuarioDto> Recargar(SigecDbContext db, Guid id, CancellationToken ct) =>
        (await db.Usuarios.AsNoTracking()
            .Include(u => u.UsuariosRoles).ThenInclude(ur => ur.Rol)
            .FirstAsync(u => u.Id == id, ct)).ToDto();
}

public class ActualizarUsuarioHandler : IRequestHandler<ActualizarUsuarioCommand, UsuarioDto>
{
    private readonly SigecDbContext _db;
    public ActualizarUsuarioHandler(SigecDbContext db) => _db = db;

    public async Task<UsuarioDto> Handle(ActualizarUsuarioCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoUsuarios.Codigo, ct);

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(Usuario), request.Id);

        var email = request.Datos.Email.Trim();
        var codigoEmpleado = request.Datos.CodigoEmpleado.Trim();

        if (await _db.Usuarios.AnyAsync(u => u.Id != request.Id && u.Email == email, ct))
        {
            throw new UsuarioDuplicadoException("email", email);
        }
        if (await _db.Usuarios.AnyAsync(u => u.Id != request.Id && u.CodigoEmpleado == codigoEmpleado, ct))
        {
            throw new UsuarioDuplicadoException("código de empleado", codigoEmpleado);
        }

        usuario.Nombres = request.Datos.Nombres.Trim();
        usuario.Apellidos = request.Datos.Apellidos.Trim();
        usuario.Email = email;
        usuario.CodigoEmpleado = codigoEmpleado;
        usuario.FechaModificacion = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return await CrearUsuarioHandler.Recargar(_db, usuario.Id, ct);
    }
}

public class CambiarEstadoUsuarioHandler : IRequestHandler<CambiarEstadoUsuarioCommand, UsuarioDto>
{
    private readonly SigecDbContext _db;
    public CambiarEstadoUsuarioHandler(SigecDbContext db) => _db = db;

    public async Task<UsuarioDto> Handle(CambiarEstadoUsuarioCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoUsuarios.Codigo, ct);

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(Usuario), request.Id);

        usuario.Activo = request.Activo;
        usuario.FechaModificacion = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return await CrearUsuarioHandler.Recargar(_db, usuario.Id, ct);
    }
}

/// <summary>Resetea la contraseña de un usuario (soporte administrativo) y limpia intentos
/// fallidos/bloqueo — no exige la contraseña anterior porque quien la ejecuta es un administrador,
/// no el propio usuario.</summary>
public class ResetearContrasenaHandler : IRequestHandler<ResetearContrasenaCommand>
{
    private readonly SigecDbContext _db;
    public ResetearContrasenaHandler(SigecDbContext db) => _db = db;

    public async Task Handle(ResetearContrasenaCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoUsuarios.Codigo, ct);

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(Usuario), request.Id);

        usuario.HashContrasena = BCrypt.Net.BCrypt.HashPassword(request.ContrasenaNueva, workFactor: 11);
        usuario.IntentosFallidos = 0;
        usuario.FechaBloqueo = null;
        usuario.FechaModificacion = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
    }
}

/// <summary>Reemplaza el set completo de roles asignados a un usuario.</summary>
public class AsignarRolesUsuarioHandler : IRequestHandler<AsignarRolesUsuarioCommand, UsuarioDto>
{
    private readonly SigecDbContext _db;
    public AsignarRolesUsuarioHandler(SigecDbContext db) => _db = db;

    public async Task<UsuarioDto> Handle(AsignarRolesUsuarioCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoUsuarios.Codigo, ct);

        var usuario = await _db.Usuarios
            .Include(u => u.UsuariosRoles)
            .FirstOrDefaultAsync(u => u.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(Usuario), request.Id);

        var rolesIds = request.RolesIds.Distinct().ToList();
        if (rolesIds.Count > 0)
        {
            var existentes = await _db.Roles.Where(r => rolesIds.Contains(r.Id)).Select(r => r.Id).ToListAsync(ct);
            var faltante = rolesIds.FirstOrDefault(id => !existentes.Contains(id));
            if (faltante != 0)
            {
                throw new RolInexistenteException(faltante);
            }
        }

        _db.UsuariosRoles.RemoveRange(usuario.UsuariosRoles);
        usuario.UsuariosRoles = rolesIds.Select(rolId => new UsuarioRol { UsuarioId = usuario.Id, RolId = rolId }).ToList();

        await _db.SaveChangesAsync(ct);
        return await CrearUsuarioHandler.Recargar(_db, usuario.Id, ct);
    }
}
