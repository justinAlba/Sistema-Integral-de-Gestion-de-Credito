using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Roles;
using SIGEC.API.CQRS.Commands.Roles;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.API.CQRS.Handlers.Usuarios;
using SIGEC.API.CQRS.Queries.Roles;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Roles;

public class ObtenerRolesHandler : IRequestHandler<ObtenerRolesQuery, IReadOnlyList<RolDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerRolesHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<RolDto>> Handle(ObtenerRolesQuery request, CancellationToken ct) =>
        await _db.Roles.AsNoTracking()
            .Include(r => r.RolesPermisos).ThenInclude(rp => rp.Permiso)
            .OrderBy(r => r.Nombre)
            .Select(r => r.ToDto())
            .ToListAsync(ct);
}

public class ObtenerPermisosHandler : IRequestHandler<ObtenerPermisosQuery, IReadOnlyList<PermisoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerPermisosHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<PermisoDto>> Handle(ObtenerPermisosQuery request, CancellationToken ct) =>
        await _db.Permisos.AsNoTracking()
            .OrderBy(p => p.Modulo).ThenBy(p => p.Nombre)
            .Select(p => p.ToDto())
            .ToListAsync(ct);
}

/// <summary>Reemplaza el set completo de permisos de un rol (matriz Rol×Permiso de administración).
/// Roles y Permisos en sí son catálogos fijos (SeedData) — sólo se reconfigura qué permiso tiene
/// cada rol, igual que <see cref="AsignarRolesUsuarioHandler"/> hace del lado de Usuario.</summary>
public class ActualizarPermisosRolHandler : IRequestHandler<ActualizarPermisosRolCommand, RolDto>
{
    private const string PermisoRequerido = "Usuarios.Administrar";
    private readonly SigecDbContext _db;
    public ActualizarPermisosRolHandler(SigecDbContext db) => _db = db;

    public async Task<RolDto> Handle(ActualizarPermisosRolCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoRequerido, ct);

        var rol = await _db.Roles
            .Include(r => r.RolesPermisos)
            .FirstOrDefaultAsync(r => r.Id == request.RolId, ct)
            ?? throw new EntidadNoEncontradaException(nameof(Rol), request.RolId);

        var permisosIds = request.PermisosIds.Distinct().ToList();
        if (permisosIds.Count > 0)
        {
            var existentes = await _db.Permisos.Where(p => permisosIds.Contains(p.Id)).Select(p => p.Id).ToListAsync(ct);
            var faltante = permisosIds.FirstOrDefault(id => !existentes.Contains(id));
            if (faltante != 0)
            {
                throw new PermisoInexistenteException(faltante);
            }
        }

        _db.RolesPermisos.RemoveRange(rol.RolesPermisos);
        rol.RolesPermisos = permisosIds
            .Select(permisoId => new RolPermiso { RolId = rol.Id, PermisoId = permisoId })
            .ToList();

        await _db.SaveChangesAsync(ct);

        return (await _db.Roles.AsNoTracking()
            .Include(r => r.RolesPermisos).ThenInclude(rp => rp.Permiso)
            .FirstAsync(r => r.Id == rol.Id, ct)).ToDto();
    }
}

/// <summary>Alta de un rol operativo nuevo — a diferencia de Permisos (fijo, sólo el código sabe
/// verificarlos), Roles sí admite alta desde la UI: es sólo una etiqueta + set de permisos.</summary>
public class CrearRolHandler : IRequestHandler<CrearRolCommand, RolDto>
{
    private const string PermisoRequerido = "Rol.Administrar";
    private readonly SigecDbContext _db;
    public CrearRolHandler(SigecDbContext db) => _db = db;

    public async Task<RolDto> Handle(CrearRolCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoRequerido, ct);

        var codigo = request.Datos.Codigo.Trim().ToUpperInvariant();
        var yaExiste = await _db.Roles.AnyAsync(r => r.Codigo == codigo, ct);
        if (yaExiste)
        {
            throw new CodigoDuplicadoException("un rol", codigo);
        }

        var permisosIds = request.Datos.PermisosIds.Distinct().ToList();
        if (permisosIds.Count > 0)
        {
            var existentes = await _db.Permisos.Where(p => permisosIds.Contains(p.Id)).Select(p => p.Id).ToListAsync(ct);
            var faltante = permisosIds.FirstOrDefault(id => !existentes.Contains(id));
            if (faltante != 0)
            {
                throw new PermisoInexistenteException(faltante);
            }
        }

        var rol = new Rol
        {
            Codigo = codigo,
            Nombre = request.Datos.Nombre.Trim(),
            Descripcion = request.Datos.Descripcion?.Trim(),
            Activo = true,
            RolesPermisos = permisosIds.Select(id => new RolPermiso { PermisoId = id }).ToList(),
        };
        _db.Roles.Add(rol);
        await _db.SaveChangesAsync(ct);

        return (await _db.Roles.AsNoTracking()
            .Include(r => r.RolesPermisos).ThenInclude(rp => rp.Permiso)
            .FirstAsync(r => r.Id == rol.Id, ct)).ToDto();
    }
}

/// <summary>Activa/inactiva un rol sin eliminarlo — un rol inactivo desaparece del selector de
/// alta de usuario pero se conserva para no romper el historial de quién tuvo qué rol.</summary>
public class CambiarEstadoRolHandler : IRequestHandler<CambiarEstadoRolCommand, RolDto>
{
    private const string PermisoRequerido = "Rol.Administrar";
    private readonly SigecDbContext _db;
    public CambiarEstadoRolHandler(SigecDbContext db) => _db = db;

    public async Task<RolDto> Handle(CambiarEstadoRolCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuarioActual, PermisoRequerido, ct);

        var rol = await _db.Roles.FirstOrDefaultAsync(r => r.Id == request.RolId, ct)
            ?? throw new EntidadNoEncontradaException(nameof(Rol), request.RolId);

        rol.Activo = request.Activo;
        await _db.SaveChangesAsync(ct);

        return (await _db.Roles.AsNoTracking()
            .Include(r => r.RolesPermisos).ThenInclude(rp => rp.Permiso)
            .FirstAsync(r => r.Id == rol.Id, ct)).ToDto();
    }
}
