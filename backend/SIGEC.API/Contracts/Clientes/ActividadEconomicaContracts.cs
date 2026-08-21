using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Clientes;

public class ActividadEconomicaDto
{
    public SituacionLaboral TipoSituacionLaboral { get; set; }
    public int SituacionLaboralId { get; set; }

    public string? Ocupacion { get; set; }
    public string? NombreEmpleador { get; set; }
    public DateOnly? FechaIngresoEmpleo { get; set; }

    public decimal IngresoMensual { get; set; }
    public decimal OtrosIngresos { get; set; }
    public decimal Remesas { get; set; }
    public decimal GastosMensuales { get; set; }
    public decimal Ahorros { get; set; }
    public int CantidadDependientes { get; set; }

    public decimal ActivoEfectivo { get; set; }
    public decimal ActivoMueble { get; set; }
    public decimal ActivoInmueble { get; set; }
    public decimal PasivoObligatorio { get; set; }
    public decimal PasivoHipotecario { get; set; }
    public decimal PasivoOtro { get; set; }
    public decimal GastoVivienda { get; set; }
    public int? TipoViviendaId { get; set; }
}

public class ActividadEconomicaRequest
{
    /// <summary>
    /// Clasificación de 5 valores por tipo de empleo (Empleado/Independiente/Desempleado/
    /// Jubilado/Estudiante). El servidor deriva <c>SituacionLaboralId</c> (el catálogo de 3
    /// bandas por antigüedad que usa el motor de scoring) a partir de este valor y
    /// <see cref="FechaIngresoEmpleo"/> — no se recibe directamente (Fase 12, ver
    /// docs/PLAN-DESARROLLO.md).
    /// </summary>
    [Required]
    public SituacionLaboral TipoSituacionLaboral { get; set; }

    [MaxLength(150)]
    public string? Ocupacion { get; set; }
    [MaxLength(200)]
    public string? NombreEmpleador { get; set; }
    public DateOnly? FechaIngresoEmpleo { get; set; }

    [Range(0, double.MaxValue)]
    public decimal IngresoMensual { get; set; }
    [Range(0, double.MaxValue)]
    public decimal OtrosIngresos { get; set; }
    [Range(0, double.MaxValue)]
    public decimal Remesas { get; set; }
    [Range(0, double.MaxValue)]
    public decimal GastosMensuales { get; set; }
    [Range(0, double.MaxValue)]
    public decimal Ahorros { get; set; }
    [Range(0, 30)]
    public int CantidadDependientes { get; set; }

    // Patrimonio declarado — nullable a propósito: el formulario actual todavía no tiene estos
    // campos (Fase 15 agregó el modelo, no la UI), así que omite estas claves al reenviar
    // ActividadEconomica en cada edición. No-nullable + UpdateFrom sin condición borraría a 0 el
    // patrimonio ya capturado por cualquier otra vía (API directa, futura UI) en cada guardado.
    // null = "no lo toques" en UpdateFrom; en el alta (ToEntity, sin nada que preservar) cae a 0.
    [Range(0, double.MaxValue)]
    public decimal? ActivoEfectivo { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? ActivoMueble { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? ActivoInmueble { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? PasivoObligatorio { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? PasivoHipotecario { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? PasivoOtro { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? GastoVivienda { get; set; }
    public int? TipoViviendaId { get; set; }
}
