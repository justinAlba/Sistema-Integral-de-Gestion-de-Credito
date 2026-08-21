using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Garantias;
using SIGEC.API.CQRS.Commands.Garantias;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Garantias;

public class CrearGarantiaHandler : IRequestHandler<CrearGarantiaCommand, GarantiaDto>
{
    private readonly SigecDbContext _db;

    public CrearGarantiaHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<GarantiaDto> Handle(CrearGarantiaCommand request, CancellationToken cancellationToken)
    {
        var existeSolicitud = await _db.Solicitudes.AnyAsync(s => s.Id == request.SolicitudId, cancellationToken);
        if (!existeSolicitud)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.SolicitudId);
        }

        var datos = request.Datos;
        var garantia = new Garantia
        {
            SolicitudId = request.SolicitudId,
            TipoGarantiaId = datos.TipoGarantiaId,
            GrupoGarantiaId = datos.GrupoGarantiaId,
            Descripcion = datos.Descripcion,
            ValorTasado = datos.ValorTasado,
            FechaTasacion = datos.FechaTasacion,
            FechaVencimientoTasacion = datos.FechaVencimientoTasacion,
            UbicacionOMatricula = datos.UbicacionOMatricula,
            IdAlterno = datos.IdAlterno,
            DireccionPropiedad = datos.DireccionPropiedad,
            NumeroRegistro = datos.NumeroRegistro,
            EsNueva = datos.EsNueva,
            FechaRecibida = datos.FechaRecibida,
            AnioConstruccion = datos.AnioConstruccion,
            Propietario = datos.Propietario,
            GaranteId = datos.GaranteId,
            CarpetaImagenes = datos.CarpetaImagenes,
            Notas = datos.Notas,
            Asegurada = datos.Asegurada,
            Aseguradora = datos.Aseguradora,
            NumeroPoliza = datos.NumeroPoliza,
            FechaPoliza = datos.FechaPoliza,
            VencePoliza = datos.VencePoliza,
        };

        if (datos.DatosVehiculo is { } v)
        {
            garantia.DatosVehiculo = new GarantiaVehiculo
            {
                Tipo = v.Tipo,
                Marca = v.Marca,
                Modelo = v.Modelo,
                Color = v.Color,
                Anio = v.Anio,
                Chasis = v.Chasis,
                NumeroMotor = v.NumeroMotor,
                NumeroSerie = v.NumeroSerie,
                EmisionMatricula = v.EmisionMatricula,
                Placa = v.Placa,
                Puertas = v.Puertas,
                Pasajeros = v.Pasajeros,
                Cilindros = v.Cilindros,
                DuenoMatricula = v.DuenoMatricula,
                CedulaDuenoMatricula = v.CedulaDuenoMatricula,
                EsPropio = v.EsPropio,
                NombreVendedor = v.NombreVendedor,
                DireccionVendedor = v.DireccionVendedor,
                CedulaVendedor = v.CedulaVendedor,
                RncPersonaFisicaVendedor = v.RncPersonaFisicaVendedor,
                FinanciadoPor = v.FinanciadoPor,
                TelefonoVendedor = v.TelefonoVendedor,
                CompradoACredito = v.CompradoACredito,
                MatriculaConOposicion = v.MatriculaConOposicion,
                ValorOrganismoRecaudador = v.ValorOrganismoRecaudador,
                ValorVenta = v.ValorVenta,
            };
        }

        if (datos.DatosInmueble is { } i)
        {
            garantia.DatosInmueble = new GarantiaInmueble
            {
                NumeroSolar = i.NumeroSolar,
                NumeroManzana = i.NumeroManzana,
                Porcion = i.Porcion,
                NumeroLibro = i.NumeroLibro,
                NumeroFolio = i.NumeroFolio,
                ProvinciaId = i.ProvinciaId,
                MunicipioId = i.MunicipioId,
                PropiedadesVivienda = i.PropiedadesVivienda,
                EstadoVivienda = i.EstadoVivienda,
                Extension = i.Extension,
                Parcela = i.Parcela,
                DistritoCatastral = i.DistritoCatastral,
                Limites = i.Limites,
                ValorTerreno = i.ValorTerreno,
                AreaTerreno = i.AreaTerreno,
                ValorConstruccion = i.ValorConstruccion,
                AreaConstruccion = i.AreaConstruccion,
            };
        }

        _db.Set<Garantia>().Add(garantia);
        await _db.SaveChangesAsync(cancellationToken);

        var creada = await _db.Set<Garantia>()
            .AsNoTracking()
            .Include(g => g.TipoGarantia)
            .Include(g => g.GrupoGarantia)
            .Include(g => g.Garante)
            .Include(g => g.DatosVehiculo)
            .Include(g => g.DatosInmueble!).ThenInclude(i => i.Provincia)
            .Include(g => g.DatosInmueble!).ThenInclude(i => i.Municipio)
            .FirstAsync(g => g.Id == garantia.Id, cancellationToken);

        return Mapear(creada);
    }

    internal static GarantiaDto Mapear(Garantia g) => new(
        g.Id, g.SolicitudId, g.TipoGarantiaId, g.TipoGarantia.Nombre, g.GrupoGarantiaId, g.GrupoGarantia.Nombre,
        g.Descripcion, g.ValorTasado, g.FechaTasacion, g.FechaVencimientoTasacion, g.Estado.ToString(),
        g.IdAlterno, g.DireccionPropiedad, g.NumeroRegistro, g.EsNueva, g.FechaRecibida,
        g.AnioConstruccion, g.Propietario, g.GaranteId, g.Garante is null ? null : $"{g.Garante.Nombres} {g.Garante.Apellidos}", g.CarpetaImagenes, g.Notas,
        g.Asegurada, g.Aseguradora, g.NumeroPoliza, g.FechaPoliza, g.VencePoliza,
        g.DatosVehiculo is null ? null : new GarantiaVehiculoDto(
            g.DatosVehiculo.Tipo, g.DatosVehiculo.Marca, g.DatosVehiculo.Modelo, g.DatosVehiculo.Color, g.DatosVehiculo.Anio,
            g.DatosVehiculo.Chasis, g.DatosVehiculo.NumeroMotor, g.DatosVehiculo.NumeroSerie, g.DatosVehiculo.EmisionMatricula,
            g.DatosVehiculo.Placa, g.DatosVehiculo.Puertas, g.DatosVehiculo.Pasajeros, g.DatosVehiculo.Cilindros,
            g.DatosVehiculo.DuenoMatricula, g.DatosVehiculo.CedulaDuenoMatricula, g.DatosVehiculo.EsPropio,
            g.DatosVehiculo.NombreVendedor, g.DatosVehiculo.DireccionVendedor, g.DatosVehiculo.CedulaVendedor, g.DatosVehiculo.RncPersonaFisicaVendedor,
            g.DatosVehiculo.FinanciadoPor, g.DatosVehiculo.TelefonoVendedor, g.DatosVehiculo.CompradoACredito, g.DatosVehiculo.MatriculaConOposicion,
            g.DatosVehiculo.ValorOrganismoRecaudador, g.DatosVehiculo.ValorVenta),
        g.DatosInmueble is null ? null : new GarantiaInmuebleDto(
            g.DatosInmueble.NumeroSolar, g.DatosInmueble.NumeroManzana, g.DatosInmueble.Porcion, g.DatosInmueble.NumeroLibro, g.DatosInmueble.NumeroFolio,
            g.DatosInmueble.ProvinciaId, g.DatosInmueble.Provincia?.Nombre, g.DatosInmueble.MunicipioId, g.DatosInmueble.Municipio?.Nombre,
            g.DatosInmueble.PropiedadesVivienda, g.DatosInmueble.EstadoVivienda,
            g.DatosInmueble.Extension, g.DatosInmueble.Parcela, g.DatosInmueble.DistritoCatastral, g.DatosInmueble.Limites,
            g.DatosInmueble.ValorTerreno, g.DatosInmueble.AreaTerreno, g.DatosInmueble.ValorConstruccion, g.DatosInmueble.AreaConstruccion));
}
