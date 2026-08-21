namespace SIGEC.Domain.Servicios;

/// <summary>
/// Entrada de la etapa 6 (docs/FLUJO-Solicitud-Credito.md § "Etapa 6 — Recomendación"). Se
/// despeja desde la capacidad, no desde lo pedido.
/// </summary>
public record EntradaRecomendacion(
    decimal IngresoGrupo,
    decimal CapacidadBase,
    decimal Reintegro,
    decimal FactorDestinoAplicado,
    decimal PorcentajeMaxEndeudamiento,
    decimal PorcentajeMaxComprometible,
    decimal TasaAnual,
    int PlazoSolicitadoMeses,
    int PlazoMinimoProducto,
    int PlazoMaximoProducto,
    decimal MontoMinimoProducto,
    decimal MontoMaximoProducto);

public record ResultadoRecomendacion(
    decimal CuotaObjetivo,
    decimal MontoRecomendado,
    int PlazoRecomendado,
    decimal CuotaRecomendada,
    string Motivo);

/// <summary>
/// Servicio puro (sin EF/HTTP): despeja monto y plazo desde la capacidad de pago cuando la
/// cuota solicitada no cabe. Reutiliza <see cref="GeneradorAmortizacion"/> para pasar de
/// "cuota objetivo" a "monto que la produce" y viceversa (método francés, único soportado).
/// </summary>
public static class CalculadoraRecomendacion
{
    public static ResultadoRecomendacion Recomendar(EntradaRecomendacion e)
    {
        // Los mismos dos topes de política que gobiernan la capacidad de pago (§4.3 del plan):
        // manda el menor.
        var topeRatio = e.IngresoGrupo * e.PorcentajeMaxEndeudamiento / 100;
        var topeResidual = (e.CapacidadBase + e.Reintegro) * e.FactorDestinoAplicado * e.PorcentajeMaxComprometible / 100;
        var cuotaObjetivo = Math.Min(topeRatio, topeResidual);

        // Con la tasa y el plazo solicitado, se despeja el monto que produce esa cuota.
        var plazo = e.PlazoSolicitadoMeses;
        var monto = DespejarMonto(cuotaObjetivo, e.TasaAnual, plazo);

        // Si el monto resultante es muy bajo para el producto, se prueba extendiendo el plazo
        // (a más plazo, más monto cabe bajo la misma cuota objetivo) hasta el máximo del producto.
        var motivoPlazo = string.Empty;
        if (monto < e.MontoMinimoProducto && plazo < e.PlazoMaximoProducto)
        {
            plazo = e.PlazoMaximoProducto;
            monto = DespejarMonto(cuotaObjetivo, e.TasaAnual, plazo);
            motivoPlazo = $" Se extendió el plazo a {plazo} meses (máximo del producto) porque a {e.PlazoSolicitadoMeses} meses el monto resultante no alcanzaba el mínimo del producto.";
        }

        monto = Math.Clamp(monto, e.MontoMinimoProducto, e.MontoMaximoProducto);
        monto = Math.Floor(monto / 1000) * 1000; // Redondeo bancario a la baja, al millar.

        var cuotaFinal = GeneradorAmortizacion.CalcularCuota(monto, e.TasaAnual, plazo);

        var motivo = $"Cuota objetivo {cuotaObjetivo:N2} = MIN(ingreso × {e.PorcentajeMaxEndeudamiento}% = {topeRatio:N2}, " +
                     $"(capacidad + reintegro) × factor × {e.PorcentajeMaxComprometible}% = {topeResidual:N2}). " +
                     $"Monto despejado a {plazo} meses y {e.TasaAnual}% anual: {monto:N2}.{motivoPlazo}";

        return new ResultadoRecomendacion(cuotaObjetivo, monto, plazo, cuotaFinal, motivo);
    }

    /// <summary>Inversa de la fórmula francesa: monto = cuota × ((1+i)^n − 1) / (i × (1+i)^n).</summary>
    private static decimal DespejarMonto(decimal cuota, decimal tasaAnual, int plazoMeses)
    {
        if (plazoMeses <= 0)
        {
            return 0;
        }

        var i = tasaAnual / 100 / 12;
        if (i == 0)
        {
            return Math.Round(cuota * plazoMeses, 2);
        }

        var factor = (decimal)Math.Pow((double)(1 + i), plazoMeses);
        return Math.Round(cuota * (factor - 1) / (i * factor), 2);
    }
}
