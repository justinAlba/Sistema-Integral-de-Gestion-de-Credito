namespace SIGEC.Domain.Entities;

/// <summary>
/// Resultado calculado y archivado del cálculo de capacidad de pago
/// (desnormalización deliberada): recomputar con datos de hoy daría otro
/// número, y lo que se archiva es la decisión que se tomó.
/// CuotaMaxima = MIN(TopeRatio, TopeResidual): los dos topes conviven y se
/// guardan ambos para poder auditar cuál mandó.
/// </summary>
public class CapacidadPago
{
    public Guid Id { get; set; }

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public Guid CondicionCreditoId { get; set; }
    public CondicionCredito CondicionCredito { get; set; } = null!;

    /// <summary>Política aplicada. Congelada al momento del cálculo.</summary>
    public Guid PoliticaCreditoId { get; set; }
    public PoliticaCredito PoliticaCredito { get; set; } = null!;

    public int DestinoCreditoId { get; set; }
    public DestinoCredito DestinoCredito { get; set; } = null!;

    /// <summary>Suma de ingresos de relacionados con ComputaIngreso = 1.</summary>
    public decimal IngresoGrupo { get; set; }

    public decimal GastosDeclarados { get; set; }

    /// <summary>Suma de cuotas de préstamos internos vigentes.</summary>
    public decimal CargaInterna { get; set; }

    /// <summary>Suma de cuotas del buró, convertidas a RD$.</summary>
    public decimal CargaExterna { get; set; }

    /// <summary>Suma de cuotas de las deudas marcadas para consolidar.</summary>
    public decimal Reintegro { get; set; }

    /// <summary>IngresoGrupo − Gastos − CargaActual.</summary>
    public decimal CapacidadBase { get; set; }

    /// <summary>Factor del destino en el momento del cálculo.</summary>
    public decimal FactorDestinoAplicado { get; set; } = 1.0000m;

    /// <summary>IngresoGrupo × %MaxEndeudamiento.</summary>
    public decimal TopeRatio { get; set; }

    /// <summary>(CapacidadBase + Reintegro) × Factor × %MaxComprometible.</summary>
    public decimal TopeResidual { get; set; }

    /// <summary>MIN(TopeRatio, TopeResidual) — invariante forzada con CHECK en la tabla.</summary>
    public decimal CuotaMaxima { get; set; }

    /// <summary>Cuota de las condiciones evaluadas.</summary>
    public decimal CuotaSolicitada { get; set; }

    /// <summary>CuotaSolicitada / IngresoGrupo × 100.</summary>
    public decimal PorcentajeEndeudamiento { get; set; }

    /// <summary>Reintegro − CuotaSolicitada. Positivo = mejora el flujo.</summary>
    public decimal BeneficioConsolidacion { get; set; }

    /// <summary>CuotaSolicitada ≤ CuotaMaxima — invariante forzada con CHECK en la tabla.</summary>
    public bool CabeEnCapacidad { get; set; }

    public DateTime FechaCalculo { get; set; } = DateTime.UtcNow;

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public ICollection<DeudaConsolidada> DeudasConsolidadas { get; set; } = new List<DeudaConsolidada>();
    public ICollection<CuentaExcluidaCarga> CuentasExcluidas { get; set; } = new List<CuentaExcluidaCarga>();
}
