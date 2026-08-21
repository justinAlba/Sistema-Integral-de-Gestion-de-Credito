using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Productos;
using SIGEC.API.CQRS.Commands.Productos;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.API.CQRS.Queries.Productos;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Productos;

file static class ProductosIncludes
{
    public static IQueryable<TipoProducto> ConCargosSeguros(this IQueryable<TipoProducto> query) =>
        query
            .Include(p => p.CargosSeguros).ThenInclude(cs => cs.ConfiguracionCargoSeguro).ThenInclude(c => c.TipoCargoSeguro)
            .Include(p => p.CargosSeguros).ThenInclude(cs => cs.ConfiguracionCargoSeguro).ThenInclude(c => c.EmpresaProveedora);
}

public class ObtenerProductosHandler : IRequestHandler<ObtenerProductosQuery, IReadOnlyList<ProductoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerProductosHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<ProductoDto>> Handle(ObtenerProductosQuery request, CancellationToken ct) =>
        await _db.TiposProducto.AsNoTracking().ConCargosSeguros()
            .OrderBy(p => p.Nombre)
            .Select(p => p.ToDto())
            .ToListAsync(ct);
}

public class ObtenerProductoPorIdHandler : IRequestHandler<ObtenerProductoPorIdQuery, ProductoDto>
{
    private readonly SigecDbContext _db;
    public ObtenerProductoPorIdHandler(SigecDbContext db) => _db = db;

    public async Task<ProductoDto> Handle(ObtenerProductoPorIdQuery request, CancellationToken ct)
    {
        var producto = await _db.TiposProducto.AsNoTracking().ConCargosSeguros()
            .FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(TipoProducto), request.Id);
        return producto.ToDto();
    }
}

public class CrearProductoHandler : IRequestHandler<CrearProductoCommand, ProductoDto>
{
    private const string PermisoRequerido = "Producto.Administrar";
    private readonly SigecDbContext _db;
    public CrearProductoHandler(SigecDbContext db) => _db = db;

    public async Task<ProductoDto> Handle(CrearProductoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);
        ValidarRangos(request.Datos);

        var codigo = request.Datos.Codigo.Trim().ToUpperInvariant();
        if (await _db.TiposProducto.AnyAsync(p => p.Codigo == codigo, ct))
        {
            throw new CodigoDuplicadoException("un producto", codigo);
        }

        var producto = new TipoProducto
        {
            Codigo = codigo,
            Nombre = request.Datos.Nombre.Trim(),
            Activo = true,
            MontoMinimo = request.Datos.MontoMinimo,
            MontoMaximo = request.Datos.MontoMaximo,
            PlazoMinimoMeses = request.Datos.PlazoMinimoMeses,
            PlazoMaximoMeses = request.Datos.PlazoMaximoMeses,
            TasaAnualDefecto = request.Datos.TasaAnualDefecto,
            TasaMoratoriaDefecto = request.Datos.TasaMoratoriaDefecto,
            ExigeGarantia = request.Datos.ExigeGarantia,
            AdmiteInicial = request.Datos.AdmiteInicial,
            PuntajeScoring = request.Datos.PuntajeScoring,
        };
        _db.TiposProducto.Add(producto);
        await _db.SaveChangesAsync(ct);

        return producto.ToDto();
    }

    internal static void ValidarRangos(CrearProductoRequest datos)
    {
        if (datos.MontoMaximo < datos.MontoMinimo)
        {
            throw new RangoInvalidoException("El monto máximo no puede ser menor que el monto mínimo.");
        }
        if (datos.PlazoMaximoMeses < datos.PlazoMinimoMeses)
        {
            throw new RangoInvalidoException("El plazo máximo no puede ser menor que el plazo mínimo.");
        }
    }
}

public class ActualizarProductoHandler : IRequestHandler<ActualizarProductoCommand, ProductoDto>
{
    private const string PermisoRequerido = "Producto.Administrar";
    private readonly SigecDbContext _db;
    public ActualizarProductoHandler(SigecDbContext db) => _db = db;

    public async Task<ProductoDto> Handle(ActualizarProductoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);
        CrearProductoHandler.ValidarRangos(request.Datos);

        var producto = await _db.TiposProducto.ConCargosSeguros().FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(TipoProducto), request.Id);

        var codigo = request.Datos.Codigo.Trim().ToUpperInvariant();
        if (codigo != producto.Codigo && await _db.TiposProducto.AnyAsync(p => p.Codigo == codigo, ct))
        {
            throw new CodigoDuplicadoException("un producto", codigo);
        }

        producto.Codigo = codigo;
        producto.Nombre = request.Datos.Nombre.Trim();
        producto.MontoMinimo = request.Datos.MontoMinimo;
        producto.MontoMaximo = request.Datos.MontoMaximo;
        producto.PlazoMinimoMeses = request.Datos.PlazoMinimoMeses;
        producto.PlazoMaximoMeses = request.Datos.PlazoMaximoMeses;
        producto.TasaAnualDefecto = request.Datos.TasaAnualDefecto;
        producto.TasaMoratoriaDefecto = request.Datos.TasaMoratoriaDefecto;
        producto.ExigeGarantia = request.Datos.ExigeGarantia;
        producto.AdmiteInicial = request.Datos.AdmiteInicial;
        producto.PuntajeScoring = request.Datos.PuntajeScoring;

        await _db.SaveChangesAsync(ct);
        return producto.ToDto();
    }
}

public class CambiarEstadoProductoHandler : IRequestHandler<CambiarEstadoProductoCommand, ProductoDto>
{
    private const string PermisoRequerido = "Producto.Administrar";
    private readonly SigecDbContext _db;
    public CambiarEstadoProductoHandler(SigecDbContext db) => _db = db;

    public async Task<ProductoDto> Handle(CambiarEstadoProductoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var producto = await _db.TiposProducto.ConCargosSeguros().FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(TipoProducto), request.Id);

        producto.Activo = request.Activo;
        await _db.SaveChangesAsync(ct);
        return producto.ToDto();
    }
}

/// <summary>Reemplaza el set completo de cargos/seguros predefinidos de un producto.</summary>
public class ActualizarCargosSegurosProductoHandler : IRequestHandler<ActualizarCargosSegurosProductoCommand, ProductoDto>
{
    private const string PermisoRequerido = "Producto.Administrar";
    private readonly SigecDbContext _db;
    public ActualizarCargosSegurosProductoHandler(SigecDbContext db) => _db = db;

    public async Task<ProductoDto> Handle(ActualizarCargosSegurosProductoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var producto = await _db.TiposProducto.ConCargosSeguros().FirstOrDefaultAsync(p => p.Id == request.ProductoId, ct)
            ?? throw new EntidadNoEncontradaException(nameof(TipoProducto), request.ProductoId);

        var configuracionesIds = request.Items.Select(i => i.ConfiguracionCargoSeguroId).Distinct().ToList();
        if (configuracionesIds.Count > 0)
        {
            var existentes = await _db.ConfiguracionesCargoSeguro
                .Where(c => configuracionesIds.Contains(c.Id)).Select(c => c.Id).ToListAsync(ct);
            var faltante = configuracionesIds.FirstOrDefault(id => !existentes.Contains(id));
            if (faltante != 0)
            {
                throw new EntidadNoEncontradaException(nameof(ConfiguracionCargoSeguro), faltante);
            }
        }

        _db.ProductosCargoSeguro.RemoveRange(producto.CargosSeguros);
        producto.CargosSeguros = request.Items
            .Select(i => new ProductoCargoSeguro
            {
                TipoProductoId = producto.Id,
                ConfiguracionCargoSeguroId = i.ConfiguracionCargoSeguroId,
                Obligatorio = i.Obligatorio,
            })
            .ToList();

        await _db.SaveChangesAsync(ct);

        var recargado = await _db.TiposProducto.AsNoTracking().ConCargosSeguros().FirstAsync(p => p.Id == producto.Id, ct);
        return recargado.ToDto();
    }
}
