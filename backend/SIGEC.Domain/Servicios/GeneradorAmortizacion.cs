using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Servicios;

/// <summary>Una fila de la tabla de amortización proyectada, sin depender de EF.</summary>
public record FilaAmortizacion(
    int Numero,
    DateOnly FechaVencimiento,
    decimal Capital,
    decimal Interes,
    decimal Seguro,
    decimal CargoTotal,
    decimal CuotaTotal,
    decimal SaldoPendiente);

/// <summary>
/// Servicio de dominio puro — sin EF, sin HTTP, fácil de probar exhaustivamente.
/// Único método soportado por ahora: francés (cuota fija). El motor de
/// recomendación (Fase 8) depende de que exista solución cerrada para
/// despejar el monto desde una cuota objetivo, algo que el método alemán no
/// ofrece — ver docs/PLAN-Motor-Capacidad-Pago.md §4.5.
/// </summary>
public static class GeneradorAmortizacion
{
    /// <summary>
    /// Cuota mensual del método francés. No incluye seguro ni comisiones —
    /// el seguro se suma aparte si la condición lo incluye (§4.5 del plan:
    /// el seguro sí compromete el flujo mensual, la comisión de cierre no).
    /// </summary>
    public static decimal CalcularCuota(decimal monto, decimal tasaAnual, int plazoMeses)
    {
        if (plazoMeses <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(plazoMeses), "El plazo debe ser mayor que cero.");
        }

        var i = (double)tasaAnual / 100.0 / 12.0;
        var n = plazoMeses;

        if (i == 0)
        {
            return Math.Round(monto / n, 2, MidpointRounding.AwayFromZero);
        }

        var factor = Math.Pow(1 + i, n);
        var cuota = (double)monto * (i * factor) / (factor - 1);
        return Math.Round((decimal)cuota, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Tabla de amortización completa (francés). <paramref name="primaSeguroMensual"/> y
    /// <paramref name="cargoMensualTotal"/> (suma de los cargos vigentes de la condición, ya
    /// prorrateados por cuota — ver docs/PLAN-Productos-Cargos-Roles.md §2) se suman a cada
    /// cuota — no afectan el cálculo de capital/interés, sólo la
    /// <see cref="FilaAmortizacion.CuotaTotal"/>.
    /// </summary>
    public static IReadOnlyList<FilaAmortizacion> GenerarTabla(
        decimal monto,
        decimal tasaAnual,
        int plazoMeses,
        DateOnly fechaPrimeraCuota,
        Periodicidad periodicidad = Periodicidad.Mensual,
        decimal primaSeguroMensual = 0,
        decimal cargoMensualTotal = 0)
    {
        var cuotaCapitalInteres = CalcularCuota(monto, tasaAnual, plazoMeses);
        var i = (double)tasaAnual / 100.0 / 12.0;
        var saldo = monto;
        var filas = new List<FilaAmortizacion>(plazoMeses);

        for (var numero = 1; numero <= plazoMeses; numero++)
        {
            var interes = Math.Round(saldo * (decimal)i, 2, MidpointRounding.AwayFromZero);
            var capital = numero == plazoMeses
                ? saldo // la última cuota salda el residual exacto de redondeo
                : Math.Round(cuotaCapitalInteres - interes, 2, MidpointRounding.AwayFromZero);
            saldo -= capital;

            var fecha = SumarPeriodo(fechaPrimeraCuota, periodicidad, numero - 1);

            filas.Add(new FilaAmortizacion(
                numero,
                fecha,
                capital,
                interes,
                primaSeguroMensual,
                cargoMensualTotal,
                capital + interes + primaSeguroMensual + cargoMensualTotal,
                Math.Max(saldo, 0)));
        }

        return filas;
    }

    private static DateOnly SumarPeriodo(DateOnly fecha, Periodicidad periodicidad, int cantidad) =>
        periodicidad switch
        {
            Periodicidad.Semanal => fecha.AddDays(7 * cantidad),
            Periodicidad.Quincenal => fecha.AddDays(15 * cantidad),
            _ => fecha.AddMonths(cantidad),
        };
}
