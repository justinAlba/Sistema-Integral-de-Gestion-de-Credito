using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Snapshot socioeconómico del cliente (1:1, clave primaria = <see cref="ClienteId"/>).
/// Alimenta el motor de scoring de capacidad de pago junto con
/// <see cref="SituacionLaboralCatalogo"/>, cuyo puntaje ya es configurable por negocio.
/// </summary>
public class ActividadEconomica
{
    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    /// <summary>
    /// Clasificación real capturada en el expediente (por tipo de empleo). Es distinta de
    /// <see cref="SituacionLaboralId"/> — ese FK apunta al catálogo de 3 bandas por
    /// ANTIGÜEDAD que usa el motor de scoring (ESTABLE/REGULAR/DEFICIENTE); ésta es la
    /// clasificación de 5 valores por TIPO que ve el analista y que se usa para saber qué
    /// bloque de campos aplica (empleado vs. independiente). <see cref="SituacionLaboralId"/>
    /// se deriva de ésta + <see cref="FechaIngresoEmpleo"/> al guardar (Fase 12, ver
    /// docs/PLAN-DESARROLLO.md — reconecta el enum de dominio, sembrado desde el inicio del
    /// proyecto pero nunca antes conectado a la entidad).
    /// </summary>
    public SituacionLaboral TipoSituacionLaboral { get; set; }

    public int SituacionLaboralId { get; set; }
    public SituacionLaboralCatalogo SituacionLaboral { get; set; } = null!;

    public string? Ocupacion { get; set; }
    public string? NombreEmpleador { get; set; }
    public DateOnly? FechaIngresoEmpleo { get; set; }

    public decimal IngresoMensual { get; set; }
    public decimal OtrosIngresos { get; set; }
    public decimal Remesas { get; set; }
    /// <summary>Gastos mensuales estimados del cliente — alimenta la variable "Ingresos vs gastos" del scoring.</summary>
    public decimal GastosMensuales { get; set; }
    public decimal Ahorros { get; set; }
    public int CantidadDependientes { get; set; }

    // Patrimonio declarado — foto de stock, complementa el flujo de ingresos/gastos de arriba.
    // Opcional a propósito: capturarlo hoy no es obligatorio para evaluar (GastosMensuales ya
    // cubre el caso mínimo), pero alimenta PATRIMONIO_NETO cuando el modelo de scoring lo active.
    public decimal ActivoEfectivo { get; set; }
    public decimal ActivoMueble { get; set; }
    public decimal ActivoInmueble { get; set; }
    public decimal PasivoObligatorio { get; set; }
    public decimal PasivoHipotecario { get; set; }
    public decimal PasivoOtro { get; set; }

    /// <summary>Parte de <see cref="GastosMensuales"/> que corresponde a vivienda (alquiler o cuota hipotecaria).</summary>
    public decimal GastoVivienda { get; set; }

    public int? TipoViviendaId { get; set; }
    public TipoVivienda? TipoVivienda { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
