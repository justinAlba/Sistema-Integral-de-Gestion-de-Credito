namespace SIGEC.Domain.Entities;

/// <summary>
/// Vector de comportamiento: 24 meses por cuenta. PK compuesta (CuentaBuroId,
/// AnioMes). Es la tabla más grande del sistema (~43 millones de filas a 3 años).
/// </summary>
public class ComportamientoCuenta
{
    public Guid CuentaBuroId { get; set; }
    public CuentaBuro CuentaBuro { get; set; } = null!;

    /// <summary>Período, formato AAAAMM. Junto con la cuenta forma la PK.</summary>
    public int AnioMes { get; set; }

    /// <summary>
    /// Atraso del mes: 0 al día, 1–7 = 30/60/90/120/150/180/181+ días.
    /// NULL = historial no disponible — deliberado en vez del carácter '–' del
    /// reporte impreso: un tipo numérico con NULL es comparable y agregable.
    /// </summary>
    public byte? Codigo { get; set; }
}
