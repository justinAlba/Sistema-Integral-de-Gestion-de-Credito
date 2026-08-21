using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Servicios;

/// <summary>
/// Traduce la clasificación real del expediente (<see cref="SituacionLaboral"/>, 5 valores por
/// tipo de empleo — la que ve el analista) al código del catálogo de 3 bandas por antigüedad
/// que usa el motor de scoring (<c>ESTABLE</c>/<c>REGULAR</c>/<c>DEFICIENTE</c>, ver
/// <c>docs/MODELO-SEMILLA-v2.md</c>). Es una regla de negocio explícita, no una casilla libre
/// del analista: Fase 12, ver docs/PLAN-DESARROLLO.md para la justificación de cada caso.
/// </summary>
public static class ClasificadorSituacionLaboral
{
    /// <summary>Código del catálogo <c>SituacionesLaborales</c> (ESTABLE/REGULAR/DEFICIENTE).</summary>
    public static string ClasificarParaScoring(SituacionLaboral tipo, DateOnly? fechaIngresoEmpleo, DateOnly hoy)
    {
        return tipo switch
        {
            // Empleado: la antigüedad decide, igual que el sistema de referencia
            // ("2 o más años en la misma empresa" = ESTABLE).
            SituacionLaboral.Empleado => AniosDesde(fechaIngresoEmpleo, hoy) >= 2 ? "ESTABLE" : "REGULAR",

            // Independiente: sin nómina que verificar, el ingreso es menos predecible que el
            // de un empleado con la misma antigüedad — se trata como REGULAR incluso si el
            // negocio es antiguo, nunca como ESTABLE ni como DEFICIENTE.
            SituacionLaboral.Independiente => "REGULAR",

            // Jubilado: la pensión es un ingreso fijo y recurrente, tan predecible como un
            // empleo estable — no hay razón de negocio para castigarlo.
            SituacionLaboral.Jubilado => "ESTABLE",

            // Estudiante y Desempleado: sin ingreso propio verificable por naturaleza.
            SituacionLaboral.Estudiante => "DEFICIENTE",
            SituacionLaboral.Desempleado => "DEFICIENTE",

            _ => "DEFICIENTE",
        };
    }

    private static int AniosDesde(DateOnly? fecha, DateOnly hoy)
    {
        if (fecha is null)
        {
            return 0;
        }

        var anios = hoy.Year - fecha.Value.Year;
        if (fecha.Value > hoy.AddYears(-anios))
        {
            anios--;
        }
        return anios;
    }
}
