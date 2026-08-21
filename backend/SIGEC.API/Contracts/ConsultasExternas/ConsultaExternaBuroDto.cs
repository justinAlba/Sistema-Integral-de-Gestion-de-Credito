using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.ConsultasExternas;

public record ConsultarBuroExternoRequest(string NumeroCedula);

/// <summary>Resumen de una consulta standalone: cabecera + cuentas, sin la relacionalidad de <c>ConsultaBuroDto</c>.</summary>
public class ConsultaExternaBuroDto
{
    public Guid Id { get; set; }
    public string NumeroCedula { get; set; } = string.Empty;
    public Guid? ClienteId { get; set; }
    public string Proveedor { get; set; } = string.Empty;
    public int Score { get; set; }
    public int CantidadCuentas { get; set; }
    public DateTime FechaConsulta { get; set; }

    /// <summary>true si esta respuesta vino de reutilizar una consulta previa dentro de los 30 días.</summary>
    public bool Reutilizada { get; set; }

    public List<CuentaExternaBuroDto> Cuentas { get; set; } = new();
}

/// <summary>
/// Cuenta tal como viene en el <c>ReporteBuro</c> crudo — deserializada de <c>RespuestaCruda</c>,
/// sin persistencia relacional propia. Misma forma que <c>SIGEC.API.Contracts.Buro.CuentaBuroDto</c>
/// (incluye <see cref="Comportamientos"/>) para que el frontend reutilice <c>BuroDetalle.tsx</c> tal
/// cual entre el buró atado a solicitud y este módulo standalone.
/// </summary>
public class CuentaExternaBuroDto
{
    /// <summary>Sintético (no hay Id de fila persistida) — sólo para keys de lista en el frontend.</summary>
    public string Id { get; set; } = string.Empty;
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
    public List<ComportamientoExternoDto> Comportamientos { get; set; } = new();
}

public class ComportamientoExternoDto
{
    public int AnioMes { get; set; }
    public byte? Codigo { get; set; }
}
