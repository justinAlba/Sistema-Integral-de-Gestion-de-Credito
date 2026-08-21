using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.CargosSeguros;
using SIGEC.API.CQRS.Commands.CargosSeguros;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.API.CQRS.Queries.CargosSeguros;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.CargosSeguros;

internal static class CargoSeguroPermisos
{
    public const string Administrar = "CargoSeguro.Administrar";
}

// ---------------------------------------------------------------------
// Empresas proveedoras
// ---------------------------------------------------------------------

public class ObtenerEmpresasProveedorasHandler : IRequestHandler<ObtenerEmpresasProveedorasQuery, IReadOnlyList<EmpresaProveedoraDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerEmpresasProveedorasHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<EmpresaProveedoraDto>> Handle(ObtenerEmpresasProveedorasQuery request, CancellationToken ct) =>
        await _db.EmpresasProveedoras.AsNoTracking().OrderBy(e => e.Nombre).Select(e => e.ToDto()).ToListAsync(ct);
}

public class CrearEmpresaProveedoraHandler : IRequestHandler<CrearEmpresaProveedoraCommand, EmpresaProveedoraDto>
{
    private readonly SigecDbContext _db;
    public CrearEmpresaProveedoraHandler(SigecDbContext db) => _db = db;

    public async Task<EmpresaProveedoraDto> Handle(CrearEmpresaProveedoraCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, CargoSeguroPermisos.Administrar, ct);

        var nombre = request.Datos.Nombre.Trim();
        if (await _db.EmpresasProveedoras.AnyAsync(e => e.Nombre == nombre, ct))
        {
            throw new CodigoDuplicadoException("una empresa proveedora", nombre);
        }

        var empresa = new EmpresaProveedora
        {
            Nombre = nombre,
            Rnc = request.Datos.Rnc?.Trim(),
            TipoEmpresa = (TipoEmpresaProveedora)request.Datos.TipoEmpresa,
            Activo = true,
        };
        _db.EmpresasProveedoras.Add(empresa);
        await _db.SaveChangesAsync(ct);
        return empresa.ToDto();
    }
}

public class CambiarEstadoEmpresaProveedoraHandler : IRequestHandler<CambiarEstadoEmpresaProveedoraCommand, EmpresaProveedoraDto>
{
    private readonly SigecDbContext _db;
    public CambiarEstadoEmpresaProveedoraHandler(SigecDbContext db) => _db = db;

    public async Task<EmpresaProveedoraDto> Handle(CambiarEstadoEmpresaProveedoraCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, CargoSeguroPermisos.Administrar, ct);
        var empresa = await _db.EmpresasProveedoras.FirstOrDefaultAsync(e => e.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(EmpresaProveedora), request.Id);
        empresa.Activo = request.Activo;
        await _db.SaveChangesAsync(ct);
        return empresa.ToDto();
    }
}

// ---------------------------------------------------------------------
// Tipos de cargo/seguro
// ---------------------------------------------------------------------

public class ObtenerTiposCargoSeguroHandler : IRequestHandler<ObtenerTiposCargoSeguroQuery, IReadOnlyList<TipoCargoSeguroDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerTiposCargoSeguroHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<TipoCargoSeguroDto>> Handle(ObtenerTiposCargoSeguroQuery request, CancellationToken ct) =>
        await _db.TiposCargoSeguro.AsNoTracking().OrderBy(t => t.Nombre).Select(t => t.ToDto()).ToListAsync(ct);
}

public class CrearTipoCargoSeguroHandler : IRequestHandler<CrearTipoCargoSeguroCommand, TipoCargoSeguroDto>
{
    private readonly SigecDbContext _db;
    public CrearTipoCargoSeguroHandler(SigecDbContext db) => _db = db;

    public async Task<TipoCargoSeguroDto> Handle(CrearTipoCargoSeguroCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, CargoSeguroPermisos.Administrar, ct);

        var codigo = request.Datos.Codigo.Trim().ToUpperInvariant();
        if (await _db.TiposCargoSeguro.AnyAsync(t => t.Codigo == codigo, ct))
        {
            throw new CodigoDuplicadoException("un tipo de cargo/seguro", codigo);
        }

        var tipo = new TipoCargoSeguro
        {
            Codigo = codigo,
            Nombre = request.Datos.Nombre.Trim(),
            EsSeguro = request.Datos.EsSeguro,
            Activo = true,
        };
        _db.TiposCargoSeguro.Add(tipo);
        await _db.SaveChangesAsync(ct);
        return tipo.ToDto();
    }
}

public class CambiarEstadoTipoCargoSeguroHandler : IRequestHandler<CambiarEstadoTipoCargoSeguroCommand, TipoCargoSeguroDto>
{
    private readonly SigecDbContext _db;
    public CambiarEstadoTipoCargoSeguroHandler(SigecDbContext db) => _db = db;

    public async Task<TipoCargoSeguroDto> Handle(CambiarEstadoTipoCargoSeguroCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, CargoSeguroPermisos.Administrar, ct);
        var tipo = await _db.TiposCargoSeguro.FirstOrDefaultAsync(t => t.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(TipoCargoSeguro), request.Id);
        tipo.Activo = request.Activo;
        await _db.SaveChangesAsync(ct);
        return tipo.ToDto();
    }
}

// ---------------------------------------------------------------------
// Configuración (el mantenimiento en sí — % por tipo+empresa)
// ---------------------------------------------------------------------

public class ObtenerConfiguracionesCargoSeguroHandler
    : IRequestHandler<ObtenerConfiguracionesCargoSeguroQuery, IReadOnlyList<ConfiguracionCargoSeguroDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerConfiguracionesCargoSeguroHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<ConfiguracionCargoSeguroDto>> Handle(ObtenerConfiguracionesCargoSeguroQuery request, CancellationToken ct) =>
        await _db.ConfiguracionesCargoSeguro.AsNoTracking()
            .Include(c => c.TipoCargoSeguro).Include(c => c.EmpresaProveedora)
            .OrderBy(c => c.TipoCargoSeguro.Nombre).ThenBy(c => c.EmpresaProveedora.Nombre)
            .Select(c => c.ToDto())
            .ToListAsync(ct);
}

public class CrearConfiguracionCargoSeguroHandler : IRequestHandler<CrearConfiguracionCargoSeguroCommand, ConfiguracionCargoSeguroDto>
{
    private readonly SigecDbContext _db;
    public CrearConfiguracionCargoSeguroHandler(SigecDbContext db) => _db = db;

    public async Task<ConfiguracionCargoSeguroDto> Handle(CrearConfiguracionCargoSeguroCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, CargoSeguroPermisos.Administrar, ct);

        var tipo = await _db.TiposCargoSeguro.FirstOrDefaultAsync(t => t.Id == request.Datos.TipoCargoSeguroId, ct)
            ?? throw new EntidadNoEncontradaException(nameof(TipoCargoSeguro), request.Datos.TipoCargoSeguroId);
        var empresa = await _db.EmpresasProveedoras.FirstOrDefaultAsync(e => e.Id == request.Datos.EmpresaProveedoraId, ct)
            ?? throw new EntidadNoEncontradaException(nameof(EmpresaProveedora), request.Datos.EmpresaProveedoraId);

        var yaExiste = await _db.ConfiguracionesCargoSeguro.AnyAsync(
            c => c.TipoCargoSeguroId == tipo.Id && c.EmpresaProveedoraId == empresa.Id, ct);
        if (yaExiste)
        {
            throw new CodigoDuplicadoException("una configuración", $"{tipo.Nombre} / {empresa.Nombre}");
        }

        var configuracion = new ConfiguracionCargoSeguro
        {
            TipoCargoSeguroId = tipo.Id,
            EmpresaProveedoraId = empresa.Id,
            Porcentaje = request.Datos.Porcentaje,
            Activo = true,
        };
        _db.ConfiguracionesCargoSeguro.Add(configuracion);
        await _db.SaveChangesAsync(ct);

        configuracion.TipoCargoSeguro = tipo;
        configuracion.EmpresaProveedora = empresa;
        return configuracion.ToDto();
    }
}

public class CambiarEstadoConfiguracionCargoSeguroHandler
    : IRequestHandler<CambiarEstadoConfiguracionCargoSeguroCommand, ConfiguracionCargoSeguroDto>
{
    private readonly SigecDbContext _db;
    public CambiarEstadoConfiguracionCargoSeguroHandler(SigecDbContext db) => _db = db;

    public async Task<ConfiguracionCargoSeguroDto> Handle(CambiarEstadoConfiguracionCargoSeguroCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, CargoSeguroPermisos.Administrar, ct);
        var configuracion = await _db.ConfiguracionesCargoSeguro
            .Include(c => c.TipoCargoSeguro).Include(c => c.EmpresaProveedora)
            .FirstOrDefaultAsync(c => c.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(ConfiguracionCargoSeguro), request.Id);
        configuracion.Activo = request.Activo;
        await _db.SaveChangesAsync(ct);
        return configuracion.ToDto();
    }
}

/// <summary>Calcula, sin persistir nada, cuánto quedaría el cargo/seguro mensual para un capital y
/// plazo dados — la misma fórmula (capital × % / plazo) que aplica el desembolso real. Sólo exige
/// sesión válida, no el permiso de administrar: cualquiera armando una solicitud necesita esto.</summary>
public class CalcularCargoSeguroHandler : IRequestHandler<CalcularCargoSeguroQuery, CalculoCargoSeguroDto>
{
    private readonly SigecDbContext _db;
    public CalcularCargoSeguroHandler(SigecDbContext db) => _db = db;

    public async Task<CalculoCargoSeguroDto> Handle(CalcularCargoSeguroQuery request, CancellationToken ct)
    {
        var datos = request.Datos;
        var configuracion = await _db.ConfiguracionesCargoSeguro.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == datos.ConfiguracionCargoSeguroId, ct)
            ?? throw new EntidadNoEncontradaException(nameof(ConfiguracionCargoSeguro), datos.ConfiguracionCargoSeguroId);

        var montoTotal = Math.Round(datos.Capital * configuracion.Porcentaje / 100m, 2, MidpointRounding.AwayFromZero);
        var montoMensual = Math.Round(montoTotal / datos.PlazoMeses, 2, MidpointRounding.AwayFromZero);

        return new CalculoCargoSeguroDto(configuracion.Id, datos.Capital, datos.PlazoMeses, configuracion.Porcentaje, montoTotal, montoMensual);
    }
}
