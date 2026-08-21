namespace SIGEC.Domain.Entities;

/// <summary>
/// Registro de cada cambio manual sobre un indicador automático. Apunta a
/// TRAMOS, nunca a texto libre: guardar un valor suelto impediría recomputar.
/// </summary>
public class SobrescrituraEvaluacion
{
    public Guid Id { get; set; }

    public Guid DetalleEvaluacionId { get; set; }
    public DetalleEvaluacion DetalleEvaluacion { get; set; } = null!;

    /// <summary>Tramo que el motor resolvió.</summary>
    public Guid? TramoOriginalId { get; set; }
    public TramoScoring? TramoOriginal { get; set; }

    /// <summary>Tramo que el usuario impuso.</summary>
    public Guid TramoAsignadoId { get; set; }
    public TramoScoring TramoAsignado { get; set; } = null!;

    public decimal PuntajeOriginal { get; set; }
    public decimal PuntajeAsignado { get; set; }

    /// <summary>Quién lo hizo. Debe tener el permiso Evaluacion.Sobrescribir.</summary>
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    /// <summary>Motivo. Obligatorio — no vacío.</summary>
    public string Justificacion { get; set; } = string.Empty;

    public DateTime FechaSobrescritura { get; set; } = DateTime.UtcNow;
}
