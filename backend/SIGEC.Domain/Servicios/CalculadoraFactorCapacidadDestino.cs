namespace SIGEC.Domain.Servicios;

/// <summary>
/// Entrada de la fórmula: los seis atributos booleanos de <c>DestinoCredito</c> que describen
/// la naturaleza del bien/uso final del préstamo (docs/PLAN-Motor-Capacidad-Pago.md,
/// docs/DICCIONARIO-DATOS.md § DestinosCredito).
/// </summary>
public record EntradaFactorCapacidadDestino(
    bool BienSeAprecia,
    bool BienSeConsume,
    bool SirveComoGarantia,
    bool GeneraGastosRecurrentes,
    bool EsProductivo,
    bool EsDiscrecional);

/// <summary>
/// Los montos que la fórmula suma o resta — configurables desde <c>PoliticaCredito</c> en vez de
/// escritos a mano en el dominio, para que el comité de riesgo pueda ajustar el criterio sin
/// tocar código. Sus valores por defecto (los que trae la política sembrada) reproducen la
/// fórmula original: base 1.00; +0.05 aprecia&amp;garantía; +0.05 productivo; −0.05 gastos
/// recurrentes; −0.05 se consume; −0.03 discrecional; acotado a [0.90, 1.05].
/// </summary>
public record ParametrosFactorCapacidadDestino(
    decimal FactorBase,
    decimal AjusteAprecioGarantia,
    decimal AjusteProductivo,
    decimal AjusteGastosRecurrentes,
    decimal AjusteConsume,
    decimal AjusteDiscrecional,
    decimal FactorMinimo,
    decimal FactorMaximo);

/// <summary>
/// Deriva <c>DestinoCredito.FactorCapacidad</c> de sus seis atributos booleanos — el ajuste a la
/// capacidad de pago no es un número arbitrario que el administrador escribe a ojo, se explica:
/// <see cref="ParametrosFactorCapacidadDestino.FactorBase"/> + un ajuste por cada atributo que
/// aplique, acotado a [<see cref="ParametrosFactorCapacidadDestino.FactorMinimo"/>,
/// <see cref="ParametrosFactorCapacidadDestino.FactorMaximo"/>] — ambos configurables desde
/// <c>PoliticaCredito</c> (Fase 23). <c>CK_DestinosCredito_Factor</c> en la base sólo es un
/// respaldo amplio contra datos corruptos, no el tope real. <c>RiesgoDeterioro</c>
/// deliberadamente no entra aquí: se atiende exigiendo seguro (<c>RequiereSeguro</c>), no con un
/// descuento sobre la capacidad.
/// </summary>
public static class CalculadoraFactorCapacidadDestino
{
    public static decimal Calcular(EntradaFactorCapacidadDestino entrada, ParametrosFactorCapacidadDestino parametros)
    {
        var factor = parametros.FactorBase;

        if (entrada.BienSeAprecia && entrada.SirveComoGarantia)
        {
            factor += parametros.AjusteAprecioGarantia;
        }
        if (entrada.EsProductivo)
        {
            factor += parametros.AjusteProductivo;
        }
        if (entrada.GeneraGastosRecurrentes)
        {
            factor += parametros.AjusteGastosRecurrentes;
        }
        if (entrada.BienSeConsume)
        {
            factor += parametros.AjusteConsume;
        }
        if (entrada.EsDiscrecional)
        {
            factor += parametros.AjusteDiscrecional;
        }

        return Math.Clamp(factor, parametros.FactorMinimo, parametros.FactorMaximo);
    }
}
