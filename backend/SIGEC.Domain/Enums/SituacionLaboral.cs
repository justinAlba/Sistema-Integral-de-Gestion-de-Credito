namespace SIGEC.Domain.Enums;

/// <summary>
/// Determina qué bloque de campos de <see cref="Entities.ActividadEconomica"/>
/// aplica (empleado vs. independiente) y alimenta el motor de scoring.
/// </summary>
public enum SituacionLaboral
{
    Empleado = 1,
    Independiente = 2,
    Desempleado = 3,
    Jubilado = 4,
    Estudiante = 5,
}
