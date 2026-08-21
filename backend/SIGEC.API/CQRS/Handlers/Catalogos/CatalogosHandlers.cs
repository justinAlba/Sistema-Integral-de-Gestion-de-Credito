using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Catalogos;
using SIGEC.API.CQRS.Queries.Catalogos;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Catalogos;

public class ObtenerProvinciasHandler : IRequestHandler<ObtenerProvinciasQuery, IReadOnlyList<ProvinciaDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerProvinciasHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<ProvinciaDto>> Handle(ObtenerProvinciasQuery request, CancellationToken ct) =>
        await _db.Provincias.AsNoTracking().Where(p => p.Activo).OrderBy(p => p.Nombre)
            .Select(p => new ProvinciaDto(p.Id, p.Codigo, p.Nombre, p.Activo)).ToListAsync(ct);
}

public class ObtenerMunicipiosHandler : IRequestHandler<ObtenerMunicipiosQuery, IReadOnlyList<MunicipioDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerMunicipiosHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<MunicipioDto>> Handle(ObtenerMunicipiosQuery request, CancellationToken ct)
    {
        var query = _db.Municipios.AsNoTracking().Where(m => m.Activo);
        if (request.ProvinciaId is not null)
        {
            query = query.Where(m => m.ProvinciaId == request.ProvinciaId);
        }
        return await query.OrderBy(m => m.Nombre)
            .Select(m => new MunicipioDto(m.Id, m.Codigo, m.Nombre, m.Activo, m.ProvinciaId)).ToListAsync(ct);
    }
}

public class ObtenerSectoresHandler : IRequestHandler<ObtenerSectoresQuery, IReadOnlyList<SectorDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerSectoresHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<SectorDto>> Handle(ObtenerSectoresQuery request, CancellationToken ct)
    {
        var query = _db.Sectores.AsNoTracking().Where(s => s.Activo);
        if (request.MunicipioId is not null)
        {
            query = query.Where(s => s.MunicipioId == request.MunicipioId);
        }
        return await query.OrderBy(s => s.Nombre)
            .Select(s => new SectorDto(s.Id, s.Codigo, s.Nombre, s.Activo, s.MunicipioId)).ToListAsync(ct);
    }
}

public class ObtenerMonedasHandler : IRequestHandler<ObtenerMonedasQuery, IReadOnlyList<MonedaDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerMonedasHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<MonedaDto>> Handle(ObtenerMonedasQuery request, CancellationToken ct) =>
        await _db.Monedas.AsNoTracking().Where(m => m.Activo).OrderBy(m => m.Nombre)
            .Select(m => new MonedaDto(m.Id, m.Codigo, m.Nombre, m.Activo, m.Simbolo, m.EsLocal)).ToListAsync(ct);
}

public class ObtenerTiposProductoHandler : IRequestHandler<ObtenerTiposProductoQuery, IReadOnlyList<TipoProductoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerTiposProductoHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<TipoProductoDto>> Handle(ObtenerTiposProductoQuery request, CancellationToken ct)
    {
        var entidades = await _db.TiposProducto.AsNoTracking().Where(t => t.Activo).OrderBy(t => t.Nombre).ToListAsync(ct);
        return entidades.Select(t => t.ToDto()).ToList();
    }
}

public class ObtenerDestinosCreditoHandler : IRequestHandler<ObtenerDestinosCreditoQuery, IReadOnlyList<DestinoCreditoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerDestinosCreditoHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<DestinoCreditoDto>> Handle(ObtenerDestinosCreditoQuery request, CancellationToken ct)
    {
        var entidades = await _db.DestinosCredito.AsNoTracking().Where(d => d.Activo).OrderBy(d => d.Nombre).ToListAsync(ct);
        return entidades.Select(d => d.ToDto()).ToList();
    }
}

public class ObtenerGruposGarantiaHandler : IRequestHandler<ObtenerGruposGarantiaQuery, IReadOnlyList<GrupoGarantiaDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerGruposGarantiaHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<GrupoGarantiaDto>> Handle(ObtenerGruposGarantiaQuery request, CancellationToken ct)
    {
        var entidades = await _db.GruposGarantia.AsNoTracking().Where(g => g.Activo).OrderBy(g => g.Nombre).ToListAsync(ct);
        return entidades.Select(g => g.ToDto()).ToList();
    }
}

public class ObtenerTiposGarantiaHandler : IRequestHandler<ObtenerTiposGarantiaQuery, IReadOnlyList<TipoGarantiaDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerTiposGarantiaHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<TipoGarantiaDto>> Handle(ObtenerTiposGarantiaQuery request, CancellationToken ct)
    {
        var entidades = await _db.TiposGarantia.AsNoTracking().Where(t => t.Activo).OrderBy(t => t.Nombre).ToListAsync(ct);
        return entidades.Select(t => t.ToDto()).ToList();
    }
}

public class ObtenerClasificacionesPrestamoHandler : IRequestHandler<ObtenerClasificacionesPrestamoQuery, IReadOnlyList<ClasificacionPrestamoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerClasificacionesPrestamoHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<ClasificacionPrestamoDto>> Handle(ObtenerClasificacionesPrestamoQuery request, CancellationToken ct)
    {
        var entidades = await _db.ClasificacionesPrestamo.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.DiasMoraDesde).ToListAsync(ct);
        return entidades.Select(c => c.ToDto()).ToList();
    }
}

public class ObtenerCategoriasRiesgoClienteHandler : IRequestHandler<ObtenerCategoriasRiesgoClienteQuery, IReadOnlyList<CategoriaRiesgoClienteDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerCategoriasRiesgoClienteHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<CategoriaRiesgoClienteDto>> Handle(ObtenerCategoriasRiesgoClienteQuery request, CancellationToken ct)
    {
        var entidades = await _db.CategoriasRiesgoCliente.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.Orden).ToListAsync(ct);
        return entidades.Select(c => c.ToDto()).ToList();
    }
}

public class ObtenerTiposViviendaHandler : IRequestHandler<ObtenerTiposViviendaQuery, IReadOnlyList<TipoViviendaDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerTiposViviendaHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<TipoViviendaDto>> Handle(ObtenerTiposViviendaQuery request, CancellationToken ct)
    {
        var entidades = await _db.TiposVivienda.AsNoTracking().Where(t => t.Activo).OrderBy(t => t.Orden).ToListAsync(ct);
        return entidades.Select(t => t.ToDto()).ToList();
    }
}

public class ObtenerTiposDocumentoHandler : IRequestHandler<ObtenerTiposDocumentoQuery, IReadOnlyList<TipoDocumentoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerTiposDocumentoHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<TipoDocumentoDto>> Handle(ObtenerTiposDocumentoQuery request, CancellationToken ct)
    {
        var entidades = await _db.TiposDocumento.AsNoTracking().Where(t => t.Activo).OrderBy(t => t.Nombre).ToListAsync(ct);
        return entidades.Select(t => t.ToDto()).ToList();
    }
}

public class ObtenerSituacionesLaboralesHandler : IRequestHandler<ObtenerSituacionesLaboralesQuery, IReadOnlyList<SituacionLaboralDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerSituacionesLaboralesHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<SituacionLaboralDto>> Handle(ObtenerSituacionesLaboralesQuery request, CancellationToken ct)
    {
        var entidades = await _db.SituacionesLaborales.AsNoTracking().Where(s => s.Activo).OrderByDescending(s => s.PuntajeScoring).ToListAsync(ct);
        return entidades.Select(s => s.ToDto()).ToList();
    }
}

public class ObtenerTiposRelacionadoHandler : IRequestHandler<ObtenerTiposRelacionadoQuery, IReadOnlyList<TipoRelacionadoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerTiposRelacionadoHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<TipoRelacionadoDto>> Handle(ObtenerTiposRelacionadoQuery request, CancellationToken ct)
    {
        var entidades = await _db.TiposRelacionado.AsNoTracking().Where(t => t.Activo).OrderBy(t => t.Nombre).ToListAsync(ct);
        return entidades.Select(t => t.ToDto()).ToList();
    }
}

public class ObtenerAcreedoresHandler : IRequestHandler<ObtenerAcreedoresQuery, IReadOnlyList<AcreedorDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerAcreedoresHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<AcreedorDto>> Handle(ObtenerAcreedoresQuery request, CancellationToken ct)
    {
        var entidades = await _db.Acreedores.AsNoTracking().Where(a => a.Activo).OrderBy(a => a.Nombre).ToListAsync(ct);
        return entidades.Select(a => a.ToDto()).ToList();
    }
}

public class ObtenerRolesHandler : IRequestHandler<ObtenerRolesQuery, IReadOnlyList<RolDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerRolesHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<RolDto>> Handle(ObtenerRolesQuery request, CancellationToken ct)
    {
        var entidades = await _db.Roles.AsNoTracking().Where(r => r.Activo).OrderBy(r => r.Nombre).ToListAsync(ct);
        return entidades.Select(r => r.ToDto()).ToList();
    }
}

public class ObtenerPermisosHandler : IRequestHandler<ObtenerPermisosQuery, IReadOnlyList<PermisoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerPermisosHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<PermisoDto>> Handle(ObtenerPermisosQuery request, CancellationToken ct)
    {
        var entidades = await _db.Permisos.AsNoTracking().Where(p => p.Activo).OrderBy(p => p.Modulo).ThenBy(p => p.Nombre).ToListAsync(ct);
        return entidades.Select(p => p.ToDto()).ToList();
    }
}
