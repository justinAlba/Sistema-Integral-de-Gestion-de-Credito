using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Catalogos;
using SIGEC.API.Contracts.DestinosCredito;
using SIGEC.API.CQRS.Commands.DestinosCredito;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.API.CQRS.Queries.DestinosCredito;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.DestinosCredito;

public class ObtenerDestinosCreditoAdminHandler : IRequestHandler<ObtenerDestinosCreditoAdminQuery, IReadOnlyList<DestinoCreditoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerDestinosCreditoAdminHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<DestinoCreditoDto>> Handle(ObtenerDestinosCreditoAdminQuery request, CancellationToken ct) =>
        await _db.DestinosCredito.AsNoTracking().OrderBy(d => d.Nombre)
            .Select(d => d.ToDto()).ToListAsync(ct);
}

public class ObtenerDestinoCreditoPorIdHandler : IRequestHandler<ObtenerDestinoCreditoPorIdQuery, DestinoCreditoDto>
{
    private readonly SigecDbContext _db;
    public ObtenerDestinoCreditoPorIdHandler(SigecDbContext db) => _db = db;

    public async Task<DestinoCreditoDto> Handle(ObtenerDestinoCreditoPorIdQuery request, CancellationToken ct)
    {
        var destino = await _db.DestinosCredito.AsNoTracking().FirstOrDefaultAsync(d => d.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(DestinoCredito), request.Id);
        return destino.ToDto();
    }
}

public class CrearDestinoCreditoHandler : IRequestHandler<CrearDestinoCreditoCommand, DestinoCreditoDto>
{
    private const string PermisoRequerido = "Destino.Administrar";
    private readonly SigecDbContext _db;
    public CrearDestinoCreditoHandler(SigecDbContext db) => _db = db;

    public async Task<DestinoCreditoDto> Handle(CrearDestinoCreditoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var codigo = request.Datos.Codigo.Trim().ToUpperInvariant();
        if (await _db.DestinosCredito.AnyAsync(d => d.Codigo == codigo, ct))
        {
            throw new CodigoDuplicadoException("un destino de crédito", codigo);
        }

        var politicaVigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, ct)
            ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");

        var destino = new DestinoCredito
        {
            Codigo = codigo,
            Nombre = request.Datos.Nombre.Trim(),
            Activo = true,
        };
        AplicarDatos(destino, request.Datos, politicaVigente);

        _db.DestinosCredito.Add(destino);
        await _db.SaveChangesAsync(ct);

        return destino.ToDto();
    }

    /// <summary>Copia los campos del request y deriva <c>FactorCapacidad</c> con los montos de la
    /// política vigente — compartido con <see cref="ActualizarDestinoCreditoHandler"/> para que
    /// alta y edición nunca diverjan.</summary>
    internal static void AplicarDatos(DestinoCredito destino, CrearDestinoCreditoRequest datos, PoliticaCredito politicaVigente)
    {
        destino.BienSeAprecia = datos.BienSeAprecia;
        destino.BienSeConsume = datos.BienSeConsume;
        destino.SirveComoGarantia = datos.SirveComoGarantia;
        destino.GeneraGastosRecurrentes = datos.GeneraGastosRecurrentes;
        destino.EsProductivo = datos.EsProductivo;
        destino.EsDiscrecional = datos.EsDiscrecional;
        destino.RiesgoDeterioro = datos.RiesgoDeterioro;
        destino.PermiteReintegro = datos.PermiteReintegro;
        destino.RequiereGarantia = datos.RequiereGarantia;
        destino.RequiereSeguro = datos.RequiereSeguro;
        destino.RequiereEvidenciaUso = datos.RequiereEvidenciaUso;
        destino.PuntajeScoring = datos.PuntajeScoring;

        destino.FactorCapacidad = CalculadoraFactorCapacidadDestino.Calcular(
            new EntradaFactorCapacidadDestino(
                datos.BienSeAprecia, datos.BienSeConsume, datos.SirveComoGarantia,
                datos.GeneraGastosRecurrentes, datos.EsProductivo, datos.EsDiscrecional),
            new ParametrosFactorCapacidadDestino(
                politicaVigente.FactorCapacidadBase,
                politicaVigente.AjusteFactorAprecioGarantia,
                politicaVigente.AjusteFactorProductivo,
                politicaVigente.AjusteFactorGastosRecurrentes,
                politicaVigente.AjusteFactorConsume,
                politicaVigente.AjusteFactorDiscrecional,
                politicaVigente.FactorDestinoMinimo,
                politicaVigente.FactorDestinoMaximo));
    }
}

public class ActualizarDestinoCreditoHandler : IRequestHandler<ActualizarDestinoCreditoCommand, DestinoCreditoDto>
{
    private const string PermisoRequerido = "Destino.Administrar";
    private readonly SigecDbContext _db;
    public ActualizarDestinoCreditoHandler(SigecDbContext db) => _db = db;

    public async Task<DestinoCreditoDto> Handle(ActualizarDestinoCreditoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var destino = await _db.DestinosCredito.FirstOrDefaultAsync(d => d.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(DestinoCredito), request.Id);

        var codigo = request.Datos.Codigo.Trim().ToUpperInvariant();
        if (codigo != destino.Codigo && await _db.DestinosCredito.AnyAsync(d => d.Codigo == codigo, ct))
        {
            throw new CodigoDuplicadoException("un destino de crédito", codigo);
        }

        var politicaVigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, ct)
            ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");

        destino.Codigo = codigo;
        destino.Nombre = request.Datos.Nombre.Trim();
        CrearDestinoCreditoHandler.AplicarDatos(destino, request.Datos, politicaVigente);

        await _db.SaveChangesAsync(ct);
        return destino.ToDto();
    }
}

public class CambiarEstadoDestinoCreditoHandler : IRequestHandler<CambiarEstadoDestinoCreditoCommand, DestinoCreditoDto>
{
    private const string PermisoRequerido = "Destino.Administrar";
    private readonly SigecDbContext _db;
    public CambiarEstadoDestinoCreditoHandler(SigecDbContext db) => _db = db;

    public async Task<DestinoCreditoDto> Handle(CambiarEstadoDestinoCreditoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var destino = await _db.DestinosCredito.FirstOrDefaultAsync(d => d.Id == request.Id, ct)
            ?? throw new EntidadNoEncontradaException(nameof(DestinoCredito), request.Id);

        destino.Activo = request.Activo;
        await _db.SaveChangesAsync(ct);
        return destino.ToDto();
    }
}
