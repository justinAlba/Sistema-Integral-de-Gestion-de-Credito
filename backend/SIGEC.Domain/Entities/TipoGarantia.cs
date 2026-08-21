namespace SIGEC.Domain.Entities;

/// <summary>Hipotecaria, prendaria, fiduciaria, otra.</summary>
public class TipoGarantia
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Si exige avalúo formal.</summary>
    public bool RequiereTasacion { get; set; } = true;

    /// <summary>Meses que vale una tasación.</summary>
    public int? VigenciaTasacionMeses { get; set; }
}
