using SIGEC.Domain.Servicios;
using Xunit;

namespace SIGEC.Tests;

/// <summary>
/// Verifica la etapa 6 (docs/FLUJO-Solicitud-Credito.md): el monto despejado, a la tasa y
/// plazo usados, debe producir una cuota que no exceda la cuota objetivo (el redondeo al
/// millar hacia abajo es la única razón por la que la cuota final es un poco menor, nunca
/// mayor), y el despeje debe ser la inversa exacta de <see cref="GeneradorAmortizacion.CalcularCuota"/>.
/// </summary>
public class CalculadoraRecomendacionTests
{
    [Fact]
    public void Recomendar_LaCuotaResultante_NuncaExcedeLaCuotaObjetivo()
    {
        var entrada = new EntradaRecomendacion(
            IngresoGrupo: 292985.00m,
            CapacidadBase: 98035.00m,
            Reintegro: 14100.00m,
            FactorDestinoAplicado: 1.00m,
            PorcentajeMaxEndeudamiento: 33m,
            PorcentajeMaxComprometible: 40m,
            TasaAnual: 18m,
            PlazoSolicitadoMeses: 36,
            PlazoMinimoProducto: 6,
            PlazoMaximoProducto: 60,
            MontoMinimoProducto: 10000m,
            MontoMaximoProducto: 2000000m);

        var resultado = CalculadoraRecomendacion.Recomendar(entrada);

        // Tope residual manda (mismo caso semilla de la Fase 5): (98,035 + 14,100) × 1.00 × 40% = 44,854.00
        Assert.Equal(44854.00m, resultado.CuotaObjetivo);
        Assert.True(resultado.CuotaRecomendada <= resultado.CuotaObjetivo,
            $"La cuota recomendada ({resultado.CuotaRecomendada}) no debe exceder la cuota objetivo ({resultado.CuotaObjetivo}).");
        Assert.True(resultado.MontoRecomendado % 1000 == 0, "El monto se redondea al millar.");
    }

    [Fact]
    public void Recomendar_DespejarMonto_EsLaInversaDeCalcularCuota()
    {
        // Con una cuota objetivo alta y plazo/tasa fijos, el monto despejado (antes del
        // redondeo al millar y del tope del producto) debe reproducir esa misma cuota al
        // pasarlo de nuevo por CalcularCuota.
        var entrada = new EntradaRecomendacion(
            IngresoGrupo: 1000000m, CapacidadBase: 1000000m, Reintegro: 0, FactorDestinoAplicado: 1m,
            PorcentajeMaxEndeudamiento: 100m, PorcentajeMaxComprometible: 100m, // topes desactivados a propósito
            TasaAnual: 18m, PlazoSolicitadoMeses: 36, PlazoMinimoProducto: 6, PlazoMaximoProducto: 60,
            MontoMinimoProducto: 0m, MontoMaximoProducto: 100000000m);

        var resultado = CalculadoraRecomendacion.Recomendar(entrada);
        var cuotaDeVuelta = GeneradorAmortizacion.CalcularCuota(resultado.MontoRecomendado, 18m, 36);

        // Tolerancia relativa: el redondeo al millar del monto desplaza la cuota final en
        // proporción al tamaño del préstamo, nunca hacia arriba de la cuota objetivo.
        Assert.True(cuotaDeVuelta <= resultado.CuotaObjetivo, "El redondeo es siempre hacia abajo, la cuota final nunca debe superar la objetivo.");
        Assert.True(resultado.CuotaObjetivo - cuotaDeVuelta < resultado.CuotaObjetivo * 0.001m,
            $"Cuota recalculada ({cuotaDeVuelta}) debería estar cerca de la objetivo ({resultado.CuotaObjetivo}).");
    }

    [Fact]
    public void Recomendar_ExtiendePlazo_SiElMontoQuedaBajoElMinimoDelProducto()
    {
        var entrada = new EntradaRecomendacion(
            IngresoGrupo: 20000m, CapacidadBase: 5000m, Reintegro: 0, FactorDestinoAplicado: 1m,
            PorcentajeMaxEndeudamiento: 33m, PorcentajeMaxComprometible: 40m,
            TasaAnual: 18m, PlazoSolicitadoMeses: 12, PlazoMinimoProducto: 6, PlazoMaximoProducto: 60,
            MontoMinimoProducto: 50000m, MontoMaximoProducto: 2000000m);

        var resultado = CalculadoraRecomendacion.Recomendar(entrada);

        Assert.Equal(60, resultado.PlazoRecomendado);
        Assert.Contains("Se extendió el plazo", resultado.Motivo);
    }
}
