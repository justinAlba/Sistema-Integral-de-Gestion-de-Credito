namespace SIGEC.Domain.Entities;

/// <summary>
/// De dónde bebe cada indicador de scoring. Determina qué bloquea la
/// evaluación. Pertenece conceptualmente al motor de scoring (módulo H) pero
/// se modela junto a los demás catálogos sin dependencias porque
/// VariablesScoring lo referencia. Filas semilla: EXPEDIENTE (bloquea), CORE
/// (no bloquea), BURO (bloquea), SOLICITUD (bloquea), GARANTIA (bloquea sólo
/// si el producto la exige).
/// </summary>
public class OrigenDato
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Si su ausencia impide completar la evaluación.</summary>
    public bool BloqueaEvaluacion { get; set; }

    /// <summary>Texto que la pantalla de configuración muestra al elegirlo.</summary>
    public string? Descripcion { get; set; }
}
