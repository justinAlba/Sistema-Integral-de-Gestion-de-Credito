using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Nace al desembolsar una solicitud aprobada. Las condiciones no se repiten:
/// se referencian desde <see cref="CondicionCreditoId"/>. Relación 1:1 con
/// <see cref="Solicitud"/> — un préstamo nace de una única solicitud.
/// </summary>
public class Prestamo
{
    public Guid Id { get; set; }

    public string NumeroPrestamo { get; set; } = string.Empty;

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public Guid CondicionCreditoId { get; set; }
    public CondicionCredito CondicionCredito { get; set; } = null!;

    public decimal MontoDesembolsado { get; set; }
    public decimal MontoNetoDesembolsado { get; set; }
    public DateTime FechaDesembolso { get; set; } = DateTime.UtcNow;
    public MetodoDesembolso MetodoDesembolso { get; set; }
    public string? CuentaDestino { get; set; }

    /// <summary>Número de la transacción realizada. Sólo aplica cuando <see cref="MetodoDesembolso"/>
    /// es Transferencia — en Efectivo no hay cuenta destino ni referencia que registrar.</summary>
    public string? Referencia { get; set; }
    public decimal SaldoCapital { get; set; }
    public int DiasMoraActual { get; set; }
    public EstadoPrestamo Estado { get; set; } = EstadoPrestamo.Vigente;

    /// <summary>Si este préstamo nace de renovar uno anterior cancelando su saldo (práctica común
    /// en cooperativas: "reenganche"). Validado contra "Préstamo Reenganchado" + "Ref. Prést." del
    /// formulario de Advansys.</summary>
    public bool EsReenganchado { get; set; }
    public Guid? PrestamoAnteriorId { get; set; }
    public Prestamo? PrestamoAnterior { get; set; }

    public Guid UsuarioDesembolsoId { get; set; }
    public Usuario UsuarioDesembolso { get; set; } = null!;

    public ICollection<Garantia> Garantias { get; set; } = new List<Garantia>();
    public ICollection<Cuota> Cuotas { get; set; } = new List<Cuota>();
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public ICollection<NotaPrestamo> NotasPrestamo { get; set; } = new List<NotaPrestamo>();
    public ICollection<DescuentoAutomatico> DescuentosAutomaticos { get; set; } = new List<DescuentoAutomatico>();

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
