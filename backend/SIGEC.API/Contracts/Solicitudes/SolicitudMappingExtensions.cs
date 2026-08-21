using SIGEC.API.Contracts.Garantias;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Solicitudes;

/// <summary>Mapeo manual entidad ⇄ DTO. Sin AutoMapper, igual que Clientes.</summary>
public static class SolicitudMappingExtensions
{
    public static SolicitudDto ToDto(this Solicitud solicitud) => new()
    {
        Id = solicitud.Id,
        NumeroSolicitud = solicitud.NumeroSolicitud,
        ClienteId = solicitud.ClienteId,
        ClienteNombreCompleto = solicitud.Cliente is null
            ? string.Empty
            : $"{solicitud.Cliente.Nombres} {solicitud.Cliente.Apellidos}",
        TipoProductoId = solicitud.TipoProductoId,
        DestinoCreditoId = solicitud.DestinoCreditoId,
        ClasificacionPrestamoId = solicitud.ClasificacionPrestamoId,
        Estado = solicitud.Estado,
        FechaSolicitud = solicitud.FechaSolicitud,
        AnalistaAsignadoId = solicitud.AnalistaAsignadoId,
        NotasAdicionales = solicitud.NotasAdicionales,
        RazonRechazoId = solicitud.RazonRechazoId,
        MotivoRechazo = solicitud.MotivoRechazo,
        FechaDecision = solicitud.FechaDecision,
        UsuarioDecisionId = solicitud.UsuarioDecisionId,
        FechaCreacion = solicitud.FechaCreacion,
        FechaModificacion = solicitud.FechaModificacion,
        CondicionesCredito = solicitud.CondicionesCredito.Select(c => c.ToDto()).ToList(),
        Relacionados = solicitud.Relacionados.Select(r => r.ToDto()).ToList(),
        Garantias = solicitud.Garantias.Select(g => g.ToDto()).ToList(),
    };

    public static SolicitudListItemDto ToListItemDto(this Solicitud solicitud) => new()
    {
        Id = solicitud.Id,
        NumeroSolicitud = solicitud.NumeroSolicitud,
        ClienteId = solicitud.ClienteId,
        ClienteNombreCompleto = solicitud.Cliente is null
            ? string.Empty
            : $"{solicitud.Cliente.Nombres} {solicitud.Cliente.Apellidos}",
        TipoProductoId = solicitud.TipoProductoId,
        Estado = solicitud.Estado,
        FechaSolicitud = solicitud.FechaSolicitud,
        MontoSolicitado = solicitud.CondicionesCredito
            .Where(c => c.Tipo == TipoCondicionCredito.Solicitada)
            .Select(c => (decimal?)c.Monto)
            .FirstOrDefault(),
    };

    public static CondicionCreditoDto ToDto(this CondicionCredito condicion) => new()
    {
        Id = condicion.Id,
        Tipo = condicion.Tipo,
        Monto = condicion.Monto,
        PlazoMeses = condicion.PlazoMeses,
        TasaAnual = condicion.TasaAnual,
        TasaMoratoria = condicion.TasaMoratoria,
        MetodoAmortizacion = condicion.MetodoAmortizacion,
        Periodicidad = condicion.Periodicidad,
        MontoInicial = condicion.MontoInicial,
        IncluyeSeguro = condicion.IncluyeSeguro,
        ComisionPorcentaje = condicion.ComisionPorcentaje,
        DiasGracia = condicion.DiasGracia,
        DiaPago = condicion.DiaPago,
        CuotaCalculada = condicion.CuotaCalculada,
        FechaInicioPrevista = condicion.FechaInicioPrevista,
    };

    public static CondicionCredito ToEntity(this CondicionCreditoRequest request, TipoCondicionCredito tipo) => new()
    {
        Tipo = tipo,
        Monto = request.Monto,
        PlazoMeses = request.PlazoMeses,
        TasaAnual = request.TasaAnual,
        TasaMoratoria = request.TasaMoratoria,
        MetodoAmortizacion = request.MetodoAmortizacion,
        Periodicidad = request.Periodicidad,
        MontoInicial = request.MontoInicial,
        IncluyeSeguro = request.IncluyeSeguro,
        ComisionPorcentaje = request.ComisionPorcentaje,
        DiasGracia = request.DiasGracia,
        DiaPago = request.DiaPago,
        FechaInicioPrevista = request.FechaInicioPrevista,
    };

    public static void UpdateFrom(this CondicionCredito entity, CondicionCreditoRequest request)
    {
        entity.Monto = request.Monto;
        entity.PlazoMeses = request.PlazoMeses;
        entity.TasaAnual = request.TasaAnual;
        entity.TasaMoratoria = request.TasaMoratoria;
        entity.MetodoAmortizacion = request.MetodoAmortizacion;
        entity.Periodicidad = request.Periodicidad;
        entity.MontoInicial = request.MontoInicial;
        entity.IncluyeSeguro = request.IncluyeSeguro;
        entity.ComisionPorcentaje = request.ComisionPorcentaje;
        entity.DiasGracia = request.DiasGracia;
        entity.DiaPago = request.DiaPago;
        entity.FechaInicioPrevista = request.FechaInicioPrevista;
    }

    public static RelacionadoSolicitudDto ToDto(this RelacionadoSolicitud relacionado) => new()
    {
        Id = relacionado.Id,
        ClienteId = relacionado.ClienteId,
        ClienteNombreCompleto = relacionado.Cliente is null
            ? string.Empty
            : $"{relacionado.Cliente.Nombres} {relacionado.Cliente.Apellidos}",
        TipoRelacionadoId = relacionado.TipoRelacionadoId,
        EsTitular = relacionado.EsTitular,
        ComputaIngreso = relacionado.ComputaIngreso,
        IngresoReconocido = relacionado.IngresoReconocido,
        JustificacionIngreso = relacionado.JustificacionIngreso,
        Orden = relacionado.Orden,
    };

    public static RelacionadoSolicitud ToEntity(this RelacionadoSolicitudRequest request) => new()
    {
        ClienteId = request.ClienteId,
        TipoRelacionadoId = request.TipoRelacionadoId,
        EsTitular = request.EsTitular,
        ComputaIngreso = request.ComputaIngreso,
        IngresoReconocido = request.IngresoReconocido,
        JustificacionIngreso = request.JustificacionIngreso,
        Orden = request.Orden,
    };

    public static GarantiaDto ToDto(this Garantia garantia) => new()
    {
        Id = garantia.Id,
        TipoGarantiaId = garantia.TipoGarantiaId,
        GrupoGarantiaId = garantia.GrupoGarantiaId,
        Descripcion = garantia.Descripcion,
        ValorTasado = garantia.ValorTasado,
        IdAlterno = garantia.IdAlterno,
        DireccionPropiedad = garantia.DireccionPropiedad,
        NumeroRegistro = garantia.NumeroRegistro,
        EsNueva = garantia.EsNueva,
        FechaRecibida = garantia.FechaRecibida,
        AnioConstruccion = garantia.AnioConstruccion,
        Propietario = garantia.Propietario,
        GaranteId = garantia.GaranteId,
        GaranteNombre = garantia.Garante is null ? null : $"{garantia.Garante.Nombres} {garantia.Garante.Apellidos}",
        CarpetaImagenes = garantia.CarpetaImagenes,
        Notas = garantia.Notas,
        Asegurada = garantia.Asegurada,
        Aseguradora = garantia.Aseguradora,
        NumeroPoliza = garantia.NumeroPoliza,
        FechaPoliza = garantia.FechaPoliza,
        VencePoliza = garantia.VencePoliza,
        DatosVehiculo = garantia.DatosVehiculo is null ? null : new GarantiaVehiculoDto(
            garantia.DatosVehiculo.Tipo, garantia.DatosVehiculo.Marca, garantia.DatosVehiculo.Modelo, garantia.DatosVehiculo.Color, garantia.DatosVehiculo.Anio,
            garantia.DatosVehiculo.Chasis, garantia.DatosVehiculo.NumeroMotor, garantia.DatosVehiculo.NumeroSerie, garantia.DatosVehiculo.EmisionMatricula,
            garantia.DatosVehiculo.Placa, garantia.DatosVehiculo.Puertas, garantia.DatosVehiculo.Pasajeros, garantia.DatosVehiculo.Cilindros,
            garantia.DatosVehiculo.DuenoMatricula, garantia.DatosVehiculo.CedulaDuenoMatricula, garantia.DatosVehiculo.EsPropio,
            garantia.DatosVehiculo.NombreVendedor, garantia.DatosVehiculo.DireccionVendedor, garantia.DatosVehiculo.CedulaVendedor, garantia.DatosVehiculo.RncPersonaFisicaVendedor,
            garantia.DatosVehiculo.FinanciadoPor, garantia.DatosVehiculo.TelefonoVendedor, garantia.DatosVehiculo.CompradoACredito, garantia.DatosVehiculo.MatriculaConOposicion,
            garantia.DatosVehiculo.ValorOrganismoRecaudador, garantia.DatosVehiculo.ValorVenta),
        DatosInmueble = garantia.DatosInmueble is null ? null : new GarantiaInmuebleDto(
            garantia.DatosInmueble.NumeroSolar, garantia.DatosInmueble.NumeroManzana, garantia.DatosInmueble.Porcion, garantia.DatosInmueble.NumeroLibro, garantia.DatosInmueble.NumeroFolio,
            garantia.DatosInmueble.ProvinciaId, garantia.DatosInmueble.Provincia?.Nombre, garantia.DatosInmueble.MunicipioId, garantia.DatosInmueble.Municipio?.Nombre,
            garantia.DatosInmueble.PropiedadesVivienda, garantia.DatosInmueble.EstadoVivienda,
            garantia.DatosInmueble.Extension, garantia.DatosInmueble.Parcela, garantia.DatosInmueble.DistritoCatastral, garantia.DatosInmueble.Limites,
            garantia.DatosInmueble.ValorTerreno, garantia.DatosInmueble.AreaTerreno, garantia.DatosInmueble.ValorConstruccion, garantia.DatosInmueble.AreaConstruccion),
        FechaTasacion = garantia.FechaTasacion,
        FechaVencimientoTasacion = garantia.FechaVencimientoTasacion,
        UbicacionOMatricula = garantia.UbicacionOMatricula,
        Estado = garantia.Estado,
    };

    public static Garantia ToEntity(this GarantiaRequest request)
    {
        var garantia = new Garantia
        {
            TipoGarantiaId = request.TipoGarantiaId,
            GrupoGarantiaId = request.GrupoGarantiaId,
            Descripcion = request.Descripcion,
            ValorTasado = request.ValorTasado,
            FechaTasacion = request.FechaTasacion,
            FechaVencimientoTasacion = request.FechaVencimientoTasacion,
            UbicacionOMatricula = request.UbicacionOMatricula,
            Estado = EstadoGarantia.Activa,
            IdAlterno = request.IdAlterno,
            DireccionPropiedad = request.DireccionPropiedad,
            NumeroRegistro = request.NumeroRegistro,
            EsNueva = request.EsNueva,
            FechaRecibida = request.FechaRecibida,
            AnioConstruccion = request.AnioConstruccion,
            Propietario = request.Propietario,
            GaranteId = request.GaranteId,
            CarpetaImagenes = request.CarpetaImagenes,
            Notas = request.Notas,
            Asegurada = request.Asegurada,
            Aseguradora = request.Aseguradora,
            NumeroPoliza = request.NumeroPoliza,
            FechaPoliza = request.FechaPoliza,
            VencePoliza = request.VencePoliza,
        };

        if (request.DatosVehiculo is { } v)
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

        if (request.DatosInmueble is { } i)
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

        return garantia;
    }
}
