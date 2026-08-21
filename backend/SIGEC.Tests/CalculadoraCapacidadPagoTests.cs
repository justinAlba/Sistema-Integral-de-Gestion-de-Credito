using SIGEC.Domain.Servicios;

namespace SIGEC.Tests;

/// <summary>
/// Fase 5: reproduce el ejemplo resuelto de docs/MODELO-SEMILLA-v2.md como caso de
/// aceptación — si el motor deja de dar estos números exactos, algo se rompió.
/// </summary>
public class CalculadoraCapacidadPagoTests
{
    /// <summary>
    /// El caso de la semilla: consolidación de deudas, ingreso del grupo 292,985.00,
    /// gastos 180,000.00, carga externa 14,950.00 (incluye la cuenta que NO se
    /// consolida), reintegro 14,100.00 (sólo las 3 que sí se consolidan), factor de
    /// destino 1.00. El tope que manda es el residual, no el ratio — es la parte que
    /// demuestra por qué conviven los dos topes.
    /// </summary>
    [Fact]
    public void Calcular_CasoSemilla_ReproduceLosNumerosExactosDelDocumento()
    {
        var entrada = new EntradaCapacidadPago(
            IngresoGrupo: 292_985.00m,
            GastosDeclarados: 180_000.00m,
            CargaInterna: 0m,
            CargaExterna: 14_950.00m,
            Reintegro: 14_100.00m,
            FactorDestinoAplicado: 1.00m,
            CuotaSolicitada: 11_895.00m,
            PorcentajeMaxEndeudamiento: 33m,
            PorcentajeMaxComprometible: 40m);

        var resultado = CalculadoraCapacidadPago.Calcular(entrada);

        Assert.Equal(14_950.00m, resultado.CargaActual);
        Assert.Equal(98_035.00m, resultado.CapacidadBase);
        Assert.Equal(96_685.05m, resultado.TopeRatio);
        Assert.Equal(44_854.00m, resultado.TopeResidual);
        Assert.Equal(44_854.00m, resultado.CuotaMaxima);
        Assert.Equal(TopeQueManda.Residual, resultado.TopeQueManda);
        // 11,895 / 292,985 × 100 = 4.0599...% a plena precisión — el "4.06%" de los
        // documentos es el redondeo a 2 decimales que ve el analista en pantalla.
        Assert.Equal(4.0599m, resultado.PorcentajeEndeudamiento);
        Assert.Equal("4.06", Math.Round(resultado.PorcentajeEndeudamiento, 2).ToString("F2"));
        Assert.Equal(2_205.00m, resultado.BeneficioConsolidacion);
        Assert.True(resultado.CabeEnCapacidad);
    }

    [Fact]
    public void Calcular_CuotaSobreElTope_NoCabeEnCapacidad()
    {
        var entrada = new EntradaCapacidadPago(
            IngresoGrupo: 292_985.00m,
            GastosDeclarados: 180_000.00m,
            CargaInterna: 0m,
            CargaExterna: 14_950.00m,
            Reintegro: 14_100.00m,
            FactorDestinoAplicado: 1.00m,
            CuotaSolicitada: 54_605.57m, // el escenario de recomendación de docs/FLUJO §6
            PorcentajeMaxEndeudamiento: 33m,
            PorcentajeMaxComprometible: 40m);

        var resultado = CalculadoraCapacidadPago.Calcular(entrada);

        Assert.False(resultado.CabeEnCapacidad);
    }

    [Fact]
    public void Calcular_ElTopeRatioPuedeMandar_CuandoLaCapacidadResidualEsHolgada()
    {
        // Ingreso alto, gastos y carga bajos: la capacidad residual sobra y el
        // tope que limita de verdad es el ratio del 33% sobre el ingreso bruto.
        var entrada = new EntradaCapacidadPago(
            IngresoGrupo: 1_000_000m,
            GastosDeclarados: 100_000m,
            CargaInterna: 0m,
            CargaExterna: 0m,
            Reintegro: 0m,
            FactorDestinoAplicado: 1.00m,
            CuotaSolicitada: 200_000m,
            PorcentajeMaxEndeudamiento: 33m,
            PorcentajeMaxComprometible: 40m);

        var resultado = CalculadoraCapacidadPago.Calcular(entrada);

        Assert.Equal(TopeQueManda.Ratio, resultado.TopeQueManda);
        Assert.Equal(330_000m, resultado.TopeRatio);
    }

    [Fact]
    public void Calcular_IngresoGrupoCero_NoDivideEntreCero()
    {
        var entrada = new EntradaCapacidadPago(0m, 0m, 0m, 0m, 0m, 1m, 5000m, 33m, 40m);

        var resultado = CalculadoraCapacidadPago.Calcular(entrada);

        Assert.Equal(0m, resultado.PorcentajeEndeudamiento);
    }
}

/// <summary>Fase 5: método francés, cuota fija. Los valores replican la pantalla de
/// referencia del sistema base y el escenario de recomendación de docs/FLUJO-Solicitud-Credito.md.</summary>
public class GeneradorAmortizacionTests
{
    [Fact]
    public void CalcularCuota_1500000A48Meses18_5PorCiento_ReproduceElEscenarioDeRecomendacion()
    {
        var cuota = GeneradorAmortizacion.CalcularCuota(1_500_000m, 18.5m, 48);

        // docs/TAREA4 §6.5: 1,500,000 a 48 meses y 18.5% anual → 44,455.37
        Assert.Equal(44_455.37m, cuota);
    }

    [Fact]
    public void CalcularCuota_1500000A36Meses18_5PorCiento_ReproduceLoSolicitado()
    {
        var cuota = GeneradorAmortizacion.CalcularCuota(1_500_000m, 18.5m, 36);

        Assert.Equal(54_605.57m, cuota);
    }

    [Fact]
    public void GenerarTabla_UltimaCuota_SaldaElResidualExacto()
    {
        var tabla = GeneradorAmortizacion.GenerarTabla(
            100_000m, 18m, 12, new DateOnly(2026, 1, 15));

        Assert.Equal(12, tabla.Count);
        Assert.Equal(0m, tabla[^1].SaldoPendiente);
    }

    [Fact]
    public void GenerarTabla_ConSeguro_LoSumaACadaCuotaSinAlterarCapitalNiInteres()
    {
        var sinSeguro = GeneradorAmortizacion.GenerarTabla(100_000m, 18m, 12, new DateOnly(2026, 1, 15));
        var conSeguro = GeneradorAmortizacion.GenerarTabla(100_000m, 18m, 12, new DateOnly(2026, 1, 15), primaSeguroMensual: 500m);

        Assert.Equal(sinSeguro[0].Capital, conSeguro[0].Capital);
        Assert.Equal(sinSeguro[0].Interes, conSeguro[0].Interes);
        Assert.Equal(sinSeguro[0].CuotaTotal + 500m, conSeguro[0].CuotaTotal);
    }
}
