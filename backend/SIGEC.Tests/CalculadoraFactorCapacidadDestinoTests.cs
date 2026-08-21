using SIGEC.Domain.Servicios;

namespace SIGEC.Tests;

/// <summary>
/// Fase 22: <c>DestinoCredito.FactorCapacidad</c> pasa de ser un número que el seed escribía a
/// mano a derivarse en el mantenimiento nuevo (alta/edición de destinos) — este es el caso de
/// aceptación: reproduce exacto el factor de los 10 destinos ya sembrados
/// (SeedData.DestinosCredito()) más los bordes del tope [0.90, 1.05]. Si la fórmula deja de dar
/// estos números, un destino existente cambiaría de factor sin que nadie lo haya tocado.
/// </summary>
public class CalculadoraFactorCapacidadDestinoTests
{
    // Mismos montos que trae PoliticaCredito sembrada (SeedData.PoliticasCredito) — si estos
    // valores por defecto cambian, estos tests dejan de reproducir el seed a propósito.
    private static readonly ParametrosFactorCapacidadDestino ParametrosPorDefecto = new(
        FactorBase: 1.00m,
        AjusteAprecioGarantia: 0.05m,
        AjusteProductivo: 0.05m,
        AjusteGastosRecurrentes: -0.05m,
        AjusteConsume: -0.05m,
        AjusteDiscrecional: -0.03m,
        FactorMinimo: 0.90m,
        FactorMaximo: 1.05m);

    [Theory]
    // Codigo            aprecia consume garantía gastosRec productivo discrecional → factor esperado (SeedData.cs)
    [InlineData("CONSOLIDACION", false, false, false, false, false, false, 1.00)]
    [InlineData("SOLAR", true, false, true, false, false, false, 1.05)]
    [InlineData("VIVIENDA", true, false, true, false, false, false, 1.05)]
    [InlineData("REMODELACION", true, false, false, false, false, false, 1.00)]
    [InlineData("NEGOCIO", false, false, false, false, true, false, 1.05)]
    [InlineData("EDUCACION", false, false, false, false, false, false, 1.00)]
    [InlineData("SALUD", false, false, false, false, false, false, 1.00)]
    [InlineData("VEHICULO", false, false, true, true, false, false, 0.95)]
    [InlineData("CONSUMO", false, true, false, false, false, false, 0.95)]
    [InlineData("VIAJE", false, true, false, false, false, true, 0.92)]
    public void Calcular_ReproduceElFactorDeCadaDestinoSembrado(
        string codigo, bool bienSeAprecia, bool bienSeConsume, bool sirveComoGarantia,
        bool generaGastosRecurrentes, bool esProductivo, bool esDiscrecional, decimal factorEsperado)
    {
        var factor = CalculadoraFactorCapacidadDestino.Calcular(
            new EntradaFactorCapacidadDestino(
                bienSeAprecia, bienSeConsume, sirveComoGarantia, generaGastosRecurrentes, esProductivo, esDiscrecional),
            ParametrosPorDefecto);

        Assert.True(factor == factorEsperado, $"{codigo}: se esperaba factor {factorEsperado}, dio {factor}.");
    }

    [Fact]
    public void Calcular_SeApreciaPeroNoSirveDeGarantia_NoAplicaElBonoConjunto()
    {
        // El +0.05 exige AMBOS atributos a la vez (REMODELACION en el seed: se aprecia pero no
        // sirve de garantía → 1.00, no 1.05) — no basta con que se aprecie solo.
        var factor = CalculadoraFactorCapacidadDestino.Calcular(
            new EntradaFactorCapacidadDestino(
                BienSeAprecia: true, BienSeConsume: false, SirveComoGarantia: false,
                GeneraGastosRecurrentes: false, EsProductivo: false, EsDiscrecional: false),
            ParametrosPorDefecto);

        Assert.Equal(1.00m, factor);
    }

    [Fact]
    public void Calcular_TodosLosDescuentosJuntos_QuedaAcotadoAlPisoDelTope()
    {
        // 1.00 - 0.05 (gastos) - 0.05 (consume) - 0.03 (discrecional) = 0.87 → clamp a 0.90.
        var factor = CalculadoraFactorCapacidadDestino.Calcular(
            new EntradaFactorCapacidadDestino(
                BienSeAprecia: false, BienSeConsume: true, SirveComoGarantia: false,
                GeneraGastosRecurrentes: true, EsProductivo: false, EsDiscrecional: true),
            ParametrosPorDefecto);

        Assert.Equal(0.90m, factor);
    }

    [Fact]
    public void Calcular_TodosLosBonosJuntos_QuedaAcotadoAlTechoDelTope()
    {
        // 1.00 + 0.05 (aprecia&garantía) + 0.05 (productivo) = 1.10 → clamp a 1.05.
        var factor = CalculadoraFactorCapacidadDestino.Calcular(
            new EntradaFactorCapacidadDestino(
                BienSeAprecia: true, BienSeConsume: false, SirveComoGarantia: true,
                GeneraGastosRecurrentes: false, EsProductivo: true, EsDiscrecional: false),
            ParametrosPorDefecto);

        Assert.Equal(1.05m, factor);
    }

    [Fact]
    public void Calcular_ConParametrosDistintos_CambiaElResultado()
    {
        // Si el comité de riesgo sube el bono de "productivo" a +0.10 (y el techo del factor
        // para acomodarlo), el mismo destino (NEGOCIO: sólo EsProductivo) debe reflejarlo sin
        // tocar código.
        var parametrosAjustados = ParametrosPorDefecto with { AjusteProductivo = 0.10m, FactorMaximo = 1.10m };

        var factor = CalculadoraFactorCapacidadDestino.Calcular(
            new EntradaFactorCapacidadDestino(
                BienSeAprecia: false, BienSeConsume: false, SirveComoGarantia: false,
                GeneraGastosRecurrentes: false, EsProductivo: true, EsDiscrecional: false),
            parametrosAjustados);

        Assert.Equal(1.10m, factor);
    }
}
