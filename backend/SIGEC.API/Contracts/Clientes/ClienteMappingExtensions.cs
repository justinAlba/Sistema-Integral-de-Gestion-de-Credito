using SIGEC.Domain.Entities;
using SIGEC.Domain.Servicios;

namespace SIGEC.API.Contracts.Clientes;

/// <summary>Mapeo manual entidad ⇄ DTO. Sin AutoMapper: el modelo aún es simple.</summary>
public static class ClienteMappingExtensions
{
    public static ClienteDto ToDto(this Cliente cliente) => new()
    {
        Id = cliente.Id,
        TipoPersona = cliente.TipoPersona,
        TipoDocumento = cliente.TipoDocumento,
        NumeroDocumento = cliente.NumeroDocumento,
        Nombres = cliente.Nombres,
        Apellidos = cliente.Apellidos,
        FechaNacimiento = cliente.FechaNacimiento,
        Sexo = cliente.Sexo,
        Nacionalidad = cliente.Nacionalidad,
        EstadoCivil = cliente.EstadoCivil,
        Telefono = cliente.Telefono,
        TelefonoAlterno = cliente.TelefonoAlterno,
        Email = cliente.Email,
        SectorId = cliente.SectorId,
        Direccion = cliente.Direccion,
        Estado = cliente.Estado,
        FechaRegistro = cliente.FechaRegistro,
        FechaRetiro = cliente.FechaRetiro,
        Rnc = cliente.Rnc,
        EsPep = cliente.EsPep,
        TipoPep = cliente.TipoPep,
        AdministraFondosPublicos = cliente.AdministraFondosPublicos,
        FechaInicioExposicionPep = cliente.FechaInicioExposicionPep,
        FechaFinExposicionPep = cliente.FechaFinExposicionPep,
        EsGubernamental = cliente.EsGubernamental,
        CategoriaRiesgoId = cliente.CategoriaRiesgoId,
        LimiteCredito = cliente.LimiteCredito,
        EnListaSospechosos = cliente.EnListaSospechosos,
        Conyuge = cliente.Conyuge?.ToDto(),
        ActividadEconomica = cliente.ActividadEconomica?.ToDto(),
        EmpresasParticipacion = cliente.EmpresasParticipacion.Select(e => e.ToDto()).ToList(),
    };

    public static ClienteListItemDto ToListItemDto(this Cliente cliente) => new()
    {
        Id = cliente.Id,
        TipoPersona = cliente.TipoPersona,
        NumeroDocumento = cliente.NumeroDocumento,
        // Jurídica no tiene Apellidos (Nombres ya es la razón social completa) — sin el Trim,
        // el interpolado dejaría un espacio colgando al final para esos clientes.
        NombreCompleto = $"{cliente.Nombres} {cliente.Apellidos}".Trim(),
        Telefono = cliente.Telefono,
        SectorId = cliente.SectorId,
        Estado = cliente.Estado,
        FechaRegistro = cliente.FechaRegistro,
    };

    public static ConyugeDto ToDto(this Conyuge conyuge) => new()
    {
        ConyugeClienteId = conyuge.ConyugeClienteId,
        Nombres = conyuge.Nombres,
        Apellidos = conyuge.Apellidos,
        NumeroDocumento = conyuge.NumeroDocumento,
        Telefono = conyuge.Telefono,
        Ocupacion = conyuge.Ocupacion,
        IngresoMensual = conyuge.IngresoMensual,
    };

    public static Conyuge ToEntity(this ConyugeRequest request) => new()
    {
        ConyugeClienteId = request.ConyugeClienteId,
        Nombres = request.Nombres,
        Apellidos = request.Apellidos,
        NumeroDocumento = request.NumeroDocumento,
        Telefono = request.Telefono,
        Ocupacion = request.Ocupacion,
        IngresoMensual = request.IngresoMensual,
    };

    public static void UpdateFrom(this Conyuge entity, ConyugeRequest request)
    {
        entity.ConyugeClienteId = request.ConyugeClienteId;
        entity.Nombres = request.Nombres;
        entity.Apellidos = request.Apellidos;
        entity.NumeroDocumento = request.NumeroDocumento;
        entity.Telefono = request.Telefono;
        entity.Ocupacion = request.Ocupacion;
        entity.IngresoMensual = request.IngresoMensual;
    }

    public static ActividadEconomicaDto ToDto(this ActividadEconomica actividad) => new()
    {
        TipoSituacionLaboral = actividad.TipoSituacionLaboral,
        SituacionLaboralId = actividad.SituacionLaboralId,
        Ocupacion = actividad.Ocupacion,
        NombreEmpleador = actividad.NombreEmpleador,
        FechaIngresoEmpleo = actividad.FechaIngresoEmpleo,
        IngresoMensual = actividad.IngresoMensual,
        OtrosIngresos = actividad.OtrosIngresos,
        Remesas = actividad.Remesas,
        GastosMensuales = actividad.GastosMensuales,
        Ahorros = actividad.Ahorros,
        CantidadDependientes = actividad.CantidadDependientes,
        ActivoEfectivo = actividad.ActivoEfectivo,
        ActivoMueble = actividad.ActivoMueble,
        ActivoInmueble = actividad.ActivoInmueble,
        PasivoObligatorio = actividad.PasivoObligatorio,
        PasivoHipotecario = actividad.PasivoHipotecario,
        PasivoOtro = actividad.PasivoOtro,
        GastoVivienda = actividad.GastoVivienda,
        TipoViviendaId = actividad.TipoViviendaId,
    };

    public static EmpresaParticipacionDto ToDto(this EmpresaParticipacion empresa) => new()
    {
        Id = empresa.Id,
        NombreEmpresa = empresa.NombreEmpresa,
        Rnc = empresa.Rnc,
        TipoRelacion = empresa.TipoRelacion,
        PorcentajeParticipacion = empresa.PorcentajeParticipacion,
    };

    /// <summary>
    /// <paramref name="situacionLaboralId"/> ya viene resuelto por el llamador (necesita el
    /// catálogo real de BD — <see cref="ClasificadorSituacionLaboral"/> es puro y sólo conoce
    /// el código, no el Id).
    /// </summary>
    public static ActividadEconomica ToEntity(this ActividadEconomicaRequest request, int situacionLaboralId) => new()
    {
        TipoSituacionLaboral = request.TipoSituacionLaboral,
        SituacionLaboralId = situacionLaboralId,
        Ocupacion = request.Ocupacion,
        NombreEmpleador = request.NombreEmpleador,
        FechaIngresoEmpleo = request.FechaIngresoEmpleo,
        IngresoMensual = request.IngresoMensual,
        OtrosIngresos = request.OtrosIngresos,
        Remesas = request.Remesas,
        GastosMensuales = request.GastosMensuales,
        Ahorros = request.Ahorros,
        CantidadDependientes = request.CantidadDependientes,
        // Nada que preservar en un alta — null cae al 0 del entity.
        ActivoEfectivo = request.ActivoEfectivo ?? 0,
        ActivoMueble = request.ActivoMueble ?? 0,
        ActivoInmueble = request.ActivoInmueble ?? 0,
        PasivoObligatorio = request.PasivoObligatorio ?? 0,
        PasivoHipotecario = request.PasivoHipotecario ?? 0,
        PasivoOtro = request.PasivoOtro ?? 0,
        GastoVivienda = request.GastoVivienda ?? 0,
        TipoViviendaId = request.TipoViviendaId,
    };

    public static EmpresaParticipacion ToEntity(this EmpresaParticipacionRequest request) => new()
    {
        NombreEmpresa = request.NombreEmpresa,
        Rnc = request.Rnc,
        TipoRelacion = request.TipoRelacion,
        PorcentajeParticipacion = request.PorcentajeParticipacion,
    };

    /// <summary>Aplica los campos de la request sobre una entidad ya rastreada por EF Core.</summary>
    public static void UpdateFrom(this ActividadEconomica entity, ActividadEconomicaRequest request, int situacionLaboralId)
    {
        entity.TipoSituacionLaboral = request.TipoSituacionLaboral;
        entity.SituacionLaboralId = situacionLaboralId;
        entity.Ocupacion = request.Ocupacion;
        entity.NombreEmpleador = request.NombreEmpleador;
        entity.FechaIngresoEmpleo = request.FechaIngresoEmpleo;
        entity.IngresoMensual = request.IngresoMensual;
        entity.OtrosIngresos = request.OtrosIngresos;
        entity.Remesas = request.Remesas;
        entity.GastosMensuales = request.GastosMensuales;
        entity.Ahorros = request.Ahorros;
        entity.CantidadDependientes = request.CantidadDependientes;
        // Preserva el patrimonio ya cargado si esta edición no lo trae (ver nota en
        // ActividadEconomicaRequest) — sólo lo pisa cuando viene explícito.
        entity.ActivoEfectivo = request.ActivoEfectivo ?? entity.ActivoEfectivo;
        entity.ActivoMueble = request.ActivoMueble ?? entity.ActivoMueble;
        entity.ActivoInmueble = request.ActivoInmueble ?? entity.ActivoInmueble;
        entity.PasivoObligatorio = request.PasivoObligatorio ?? entity.PasivoObligatorio;
        entity.PasivoHipotecario = request.PasivoHipotecario ?? entity.PasivoHipotecario;
        entity.PasivoOtro = request.PasivoOtro ?? entity.PasivoOtro;
        entity.GastoVivienda = request.GastoVivienda ?? entity.GastoVivienda;
        entity.TipoViviendaId = request.TipoViviendaId ?? entity.TipoViviendaId;
    }
}
