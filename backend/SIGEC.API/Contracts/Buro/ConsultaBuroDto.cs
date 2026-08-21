using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Buro;

/// <summary>Detalle completo de una consulta de buró: cabecera, cuentas y vector de comportamiento.</summary>
public class ConsultaBuroDto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public Guid SolicitudId { get; set; }
    public string Proveedor { get; set; } = string.Empty;
    public int Score { get; set; }
    public DateTime FechaConsulta { get; set; }
    public int MonedaLocalId { get; set; }
    public decimal TasaCambio { get; set; }
    public int CantidadCuentas { get; set; }

    /// <summary>true si esta respuesta vino de reutilizar una consulta previa dentro de la vigencia.</summary>
    public bool Reutilizada { get; set; }

    public List<CuentaBuroDto> Cuentas { get; set; } = new();
}

public class CuentaBuroDto
{
    public Guid Id { get; set; }
    public int AcreedorId { get; set; }
    public string? AcreedorNombre { get; set; }
    public TipoProductoBuro TipoProducto { get; set; }
    public string? NumeroCuenta { get; set; }
    public int MonedaId { get; set; }
    public decimal? LimiteCredito { get; set; }
    public decimal BalanceActual { get; set; }
    public decimal BalanceEnMora { get; set; }
    public decimal CuotaMinima { get; set; }
    public DateOnly? FechaApertura { get; set; }
    public DateOnly? FechaCierre { get; set; }
    public EstatusCuentaBuro Estatus { get; set; }
    public decimal? MontoMaximoAprobado { get; set; }
    public bool EstaSaldada { get; set; }
    public List<ComportamientoCuentaDto> Comportamientos { get; set; } = new();
}

public class ComportamientoCuentaDto
{
    public int AnioMes { get; set; }
    public byte? Codigo { get; set; }
}
