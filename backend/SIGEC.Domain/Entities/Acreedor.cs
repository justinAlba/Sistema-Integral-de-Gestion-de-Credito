namespace SIGEC.Domain.Entities;

/// <summary>Institución que reporta al buró. Evita texto libre en CuentasBuro.</summary>
public class Acreedor
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Banco, cooperativa, financiera, telecom, suplidor.</summary>
    public string TipoInstitucion { get; set; } = string.Empty;

    /// <summary>Si es la propia institución. Distingue deuda interna de externa.</summary>
    public bool EsInterno { get; set; }
}
