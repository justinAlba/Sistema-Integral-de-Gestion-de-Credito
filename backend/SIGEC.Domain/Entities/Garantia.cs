using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>Colateral ofrecido en una solicitud, eventualmente vinculado al préstamo desembolsado.</summary>
public class Garantia
{
    public Guid Id { get; set; }

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public Guid? PrestamoId { get; set; }
    public Prestamo? Prestamo { get; set; }

    public int TipoGarantiaId { get; set; }
    public TipoGarantia TipoGarantia { get; set; } = null!;

    public int GrupoGarantiaId { get; set; }
    public GrupoGarantia GrupoGarantia { get; set; } = null!;

    public string Descripcion { get; set; } = string.Empty;
    public decimal ValorTasado { get; set; }
    public DateOnly? FechaTasacion { get; set; }
    public DateOnly? FechaVencimientoTasacion { get; set; }
    public string? UbicacionOMatricula { get; set; }
    public EstadoGarantia Estado { get; set; } = EstadoGarantia.Activa;

    // Campos adicionales validados contra la pestaña "Generales" del registro de garantías de
    // Advansys (docs/PLAN-MEJORA-SIGEC-desde-Advansys.md § Vertiente Garantías) — aditivos, no
    // reemplazan nada de lo ya modelado.
    public string? IdAlterno { get; set; }
    public string? DireccionPropiedad { get; set; }
    public string? NumeroRegistro { get; set; }
    public bool EsNueva { get; set; }
    public DateOnly? FechaRecibida { get; set; }
    public int? AnioConstruccion { get; set; }
    public string? Propietario { get; set; }

    /// <summary>Garante/aval sobre esta garantía puntual — un socio con expediente propio,
    /// distinto del titular de la solicitud.</summary>
    public Guid? GaranteId { get; set; }
    public Cliente? Garante { get; set; }

    public string? CarpetaImagenes { get; set; }
    public string? Notas { get; set; }

    // Seguro sobre el bien en garantía (p. ej. póliza de hogar o de vehículo) — distinto del
    // Seguro 1:1 de CondicionCredito, que asegura el crédito en sí (vida/desgravamen).
    public bool Asegurada { get; set; }
    public string? Aseguradora { get; set; }
    public string? NumeroPoliza { get; set; }
    public DateOnly? FechaPoliza { get; set; }
    public DateOnly? VencePoliza { get; set; }

    /// <summary>Presente solo cuando <see cref="TipoGarantia"/> corresponde a un vehículo.</summary>
    public GarantiaVehiculo? DatosVehiculo { get; set; }

    /// <summary>Presente solo cuando <see cref="TipoGarantia"/> corresponde a un solar/inmueble.</summary>
    public GarantiaInmueble? DatosInmueble { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
