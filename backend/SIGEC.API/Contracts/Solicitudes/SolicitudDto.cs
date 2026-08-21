using SIGEC.API.Contracts.Garantias;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Solicitudes;

/// <summary>Detalle completo de una solicitud: cabecera + condiciones + relacionados + garantías.</summary>
public class SolicitudDto
{
    public Guid Id { get; set; }
    public string NumeroSolicitud { get; set; } = string.Empty;

    public Guid ClienteId { get; set; }
    public string ClienteNombreCompleto { get; set; } = string.Empty;

    public int TipoProductoId { get; set; }
    public int DestinoCreditoId { get; set; }
    public int? ClasificacionPrestamoId { get; set; }

    public EstadoSolicitud Estado { get; set; }
    public DateTime FechaSolicitud { get; set; }

    public Guid? AnalistaAsignadoId { get; set; }
    public string? NotasAdicionales { get; set; }
    public int? RazonRechazoId { get; set; }
    public string? MotivoRechazo { get; set; }

    public DateTime? FechaDecision { get; set; }
    public Guid? UsuarioDecisionId { get; set; }

    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }

    public List<CondicionCreditoDto> CondicionesCredito { get; set; } = new();
    public List<RelacionadoSolicitudDto> Relacionados { get; set; } = new();
    public List<GarantiaDto> Garantias { get; set; } = new();
}

/// <summary>Fila liviana para el listado de solicitudes.</summary>
public class SolicitudListItemDto
{
    public Guid Id { get; set; }
    public string NumeroSolicitud { get; set; } = string.Empty;
    public Guid ClienteId { get; set; }
    public string ClienteNombreCompleto { get; set; } = string.Empty;
    public int TipoProductoId { get; set; }
    public EstadoSolicitud Estado { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public decimal? MontoSolicitado { get; set; }
}

public class CondicionCreditoDto
{
    public Guid Id { get; set; }
    public TipoCondicionCredito Tipo { get; set; }
    public decimal Monto { get; set; }
    public int PlazoMeses { get; set; }
    public decimal TasaAnual { get; set; }
    public decimal TasaMoratoria { get; set; }
    public MetodoAmortizacion MetodoAmortizacion { get; set; }
    public Periodicidad Periodicidad { get; set; }
    public decimal MontoInicial { get; set; }
    public bool IncluyeSeguro { get; set; }
    public decimal ComisionPorcentaje { get; set; }
    public int DiasGracia { get; set; }
    public int? DiaPago { get; set; }
    public decimal? CuotaCalculada { get; set; }
    public DateOnly? FechaInicioPrevista { get; set; }
}

public class RelacionadoSolicitudDto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public string ClienteNombreCompleto { get; set; } = string.Empty;
    public int TipoRelacionadoId { get; set; }
    public bool EsTitular { get; set; }
    public bool ComputaIngreso { get; set; }
    public decimal? IngresoReconocido { get; set; }
    public string? JustificacionIngreso { get; set; }
    public int Orden { get; set; }
}

public class GarantiaDto
{
    public Guid Id { get; set; }
    public int TipoGarantiaId { get; set; }
    public int GrupoGarantiaId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal ValorTasado { get; set; }
    public DateOnly? FechaTasacion { get; set; }
    public DateOnly? FechaVencimientoTasacion { get; set; }
    public string? UbicacionOMatricula { get; set; }
    public EstadoGarantia Estado { get; set; }

    public string? IdAlterno { get; set; }
    public string? DireccionPropiedad { get; set; }
    public string? NumeroRegistro { get; set; }
    public bool EsNueva { get; set; }
    public DateOnly? FechaRecibida { get; set; }
    public int? AnioConstruccion { get; set; }
    public string? Propietario { get; set; }
    public Guid? GaranteId { get; set; }
    public string? GaranteNombre { get; set; }
    public string? CarpetaImagenes { get; set; }
    public string? Notas { get; set; }

    public bool Asegurada { get; set; }
    public string? Aseguradora { get; set; }
    public string? NumeroPoliza { get; set; }
    public DateOnly? FechaPoliza { get; set; }
    public DateOnly? VencePoliza { get; set; }

    public GarantiaVehiculoDto? DatosVehiculo { get; set; }
    public GarantiaInmuebleDto? DatosInmueble { get; set; }
}
