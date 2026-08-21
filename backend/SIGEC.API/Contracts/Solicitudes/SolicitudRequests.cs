using System.ComponentModel.DataAnnotations;
using SIGEC.API.Contracts.Garantias;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Solicitudes;

public class CondicionCreditoRequest
{
    [Required]
    public decimal Monto { get; set; }
    [Required]
    public int PlazoMeses { get; set; }
    [Required]
    public decimal TasaAnual { get; set; }
    public decimal TasaMoratoria { get; set; }
    public MetodoAmortizacion MetodoAmortizacion { get; set; } = MetodoAmortizacion.Frances;
    public Periodicidad Periodicidad { get; set; } = Periodicidad.Mensual;
    public decimal MontoInicial { get; set; }
    public bool IncluyeSeguro { get; set; }
    public decimal ComisionPorcentaje { get; set; }
    public int DiasGracia { get; set; }
    public int? DiaPago { get; set; }
    public DateOnly? FechaInicioPrevista { get; set; }
}

public class RelacionadoSolicitudRequest
{
    [Required]
    public Guid ClienteId { get; set; }
    [Required]
    public int TipoRelacionadoId { get; set; }
    public bool EsTitular { get; set; }
    public bool ComputaIngreso { get; set; } = true;
    public decimal? IngresoReconocido { get; set; }
    [MaxLength(300)]
    public string? JustificacionIngreso { get; set; }
    public int Orden { get; set; }
}

public class GarantiaRequest
{
    [Required]
    public int TipoGarantiaId { get; set; }
    [Required]
    public int GrupoGarantiaId { get; set; }
    [Required, MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;
    [Required]
    public decimal ValorTasado { get; set; }
    public DateOnly? FechaTasacion { get; set; }
    public DateOnly? FechaVencimientoTasacion { get; set; }
    [MaxLength(100)]
    public string? UbicacionOMatricula { get; set; }

    [MaxLength(50)] public string? IdAlterno { get; set; }
    [MaxLength(300)] public string? DireccionPropiedad { get; set; }
    [MaxLength(50)] public string? NumeroRegistro { get; set; }
    public bool EsNueva { get; set; }
    public DateOnly? FechaRecibida { get; set; }
    public int? AnioConstruccion { get; set; }
    [MaxLength(150)] public string? Propietario { get; set; }
    public Guid? GaranteId { get; set; }
    [MaxLength(260)] public string? CarpetaImagenes { get; set; }
    [MaxLength(1000)] public string? Notas { get; set; }

    public bool Asegurada { get; set; }
    [MaxLength(150)] public string? Aseguradora { get; set; }
    [MaxLength(50)] public string? NumeroPoliza { get; set; }
    public DateOnly? FechaPoliza { get; set; }
    public DateOnly? VencePoliza { get; set; }

    /// <summary>Solo cuando el bien en garantía es un vehículo (pestaña "Garantía de Vehículo").</summary>
    public GarantiaVehiculoRequest? DatosVehiculo { get; set; }

    /// <summary>Solo cuando el bien en garantía es un solar/inmueble (pestaña "Sobre el Solar").</summary>
    public GarantiaInmuebleRequest? DatosInmueble { get; set; }
}

/// <summary>
/// Crea una solicitud. Si trae condiciones y exactamente un titular, queda en estado
/// <c>Creada</c>; si falta algo, queda en <c>Temporal</c> para completarse después.
/// </summary>
public class CrearSolicitudRequest
{
    [Required]
    public Guid ClienteId { get; set; }
    [Required]
    public int TipoProductoId { get; set; }
    [Required]
    public int DestinoCreditoId { get; set; }
    public int? ClasificacionPrestamoId { get; set; }

    [MaxLength(500)]
    public string? NotasAdicionales { get; set; }

    /// <summary>Condiciones solicitadas (monto, plazo, tasa…). Opcional si la solicitud queda Temporal.</summary>
    public CondicionCreditoRequest? Condiciones { get; set; }

    /// <summary>Cosolicitantes, exactamente uno con EsTitular=true, igual al ClienteId de la solicitud.</summary>
    public List<RelacionadoSolicitudRequest> Relacionados { get; set; } = new();

    public List<GarantiaRequest> Garantias { get; set; } = new();
}

/// <summary>Actualiza una solicitud en estado Temporal o Creada. Mismos campos que la creación.</summary>
public class ActualizarSolicitudRequest
{
    [Required]
    public int TipoProductoId { get; set; }
    [Required]
    public int DestinoCreditoId { get; set; }
    public int? ClasificacionPrestamoId { get; set; }

    [MaxLength(500)]
    public string? NotasAdicionales { get; set; }

    public CondicionCreditoRequest? Condiciones { get; set; }

    public List<RelacionadoSolicitudRequest> Relacionados { get; set; } = new();

    public List<GarantiaRequest> Garantias { get; set; } = new();
}

public class RechazarSolicitudRequest
{
    [Required]
    public int RazonRechazoId { get; set; }

    [Required, MaxLength(500)]
    public string MotivoRechazo { get; set; } = string.Empty;
}

/// <summary>Un relacionado y su nuevo valor de ComputaIngreso.</summary>
public class ComputaIngresoItemRequest
{
    [Required]
    public Guid RelacionadoId { get; set; }
    public bool ComputaIngreso { get; set; }
}

/// <summary>
/// Ajusta quiénes computan ingreso sin reabrir la solicitud completa — a diferencia de
/// <see cref="ActualizarSolicitudRequest"/>, este endpoint funciona con la solicitud ya en
/// EnProceso o Analisis (evaluación en curso), porque no toca condiciones, garantías ni la
/// lista de relacionados en sí, sólo el booleano por persona.
/// </summary>
public class ActualizarComputaIngresoRequest
{
    [Required]
    public List<ComputaIngresoItemRequest> Relacionados { get; set; } = new();
}
