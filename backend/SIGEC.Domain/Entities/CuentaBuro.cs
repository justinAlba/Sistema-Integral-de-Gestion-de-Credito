using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>Una fila por cuenta reportada dentro de una <see cref="ConsultaBuro"/>.</summary>
public class CuentaBuro
{
    public Guid Id { get; set; }

    public Guid ConsultaBuroId { get; set; }
    public ConsultaBuro ConsultaBuro { get; set; } = null!;

    public int AcreedorId { get; set; }
    public Acreedor Acreedor { get; set; } = null!;

    public TipoProductoBuro TipoProducto { get; set; }

    /// <summary>Identificador enmascarado de la cuenta.</summary>
    public string? NumeroCuenta { get; set; }

    public int MonedaId { get; set; }
    public Moneda Moneda { get; set; } = null!;

    public decimal? LimiteCredito { get; set; }
    public decimal BalanceActual { get; set; }
    public decimal BalanceEnMora { get; set; }

    /// <summary>Cuota mensual. Suma a la carga actual.</summary>
    public decimal CuotaMinima { get; set; }

    /// <summary>La más antigua entre las cuentas del cliente da el indicador Meses de Experiencia.</summary>
    public DateOnly? FechaApertura { get; set; }

    /// <summary>NULL = vigente.</summary>
    public DateOnly? FechaCierre { get; set; }

    /// <summary>Los valores Castigada y Legal fuerzan 0 puntos en el indicador Peor Castigo Legal.</summary>
    public EstatusCuentaBuro Estatus { get; set; }

    /// <summary>Mayor crédito aprobado ya saldado. Alimenta el indicador Monto Máximo Préstamos.</summary>
    public decimal? MontoMaximoAprobado { get; set; }

    public bool EstaSaldada { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public ICollection<ComportamientoCuenta> Comportamientos { get; set; } = new List<ComportamientoCuenta>();
}
