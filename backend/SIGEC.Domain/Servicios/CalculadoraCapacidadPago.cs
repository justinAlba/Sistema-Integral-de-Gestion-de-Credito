namespace SIGEC.Domain.Servicios;

/// <summary>Entradas ya resueltas desde la base de datos — este servicio no consulta nada,
/// sólo calcula. Mantenerlo puro es lo que permite probar cada tramo y cada frontera
/// sin levantar EF ni SQL Server.</summary>
public record EntradaCapacidadPago(
    decimal IngresoGrupo,
    decimal GastosDeclarados,
    decimal CargaInterna,
    decimal CargaExterna,
    decimal Reintegro,
    decimal FactorDestinoAplicado,
    decimal CuotaSolicitada,
    decimal PorcentajeMaxEndeudamiento,
    decimal PorcentajeMaxComprometible);

/// <summary>Cuál de los dos topes de política terminó gobernando el cálculo.</summary>
public enum TopeQueManda
{
    Ratio,
    Residual,
}

public record ResultadoCapacidadPago(
    decimal CargaActual,
    decimal CapacidadBase,
    decimal TopeRatio,
    decimal TopeResidual,
    decimal CuotaMaxima,
    TopeQueManda TopeQueManda,
    decimal PorcentajeEndeudamiento,
    decimal BeneficioConsolidacion,
    bool CabeEnCapacidad);

/// <summary>
/// Servicio de dominio puro — el corazón del proceso estratégico.
/// CuotaMaxima = MIN(TopeRatio, TopeResidual): los dos topes de política
/// aplican a la vez y manda el menor (§4.3 del plan). El indicador de
/// endeudamiento siempre se calcula sobre el ingreso BRUTO del grupo, nunca
/// sobre la capacidad residual — es la misma cifra que ve el socio.
/// </summary>
public static class CalculadoraCapacidadPago
{
    public static ResultadoCapacidadPago Calcular(EntradaCapacidadPago entrada)
    {
        var cargaActual = entrada.CargaInterna + entrada.CargaExterna;
        var capacidadBase = entrada.IngresoGrupo - entrada.GastosDeclarados - cargaActual;

        var topeRatio = entrada.IngresoGrupo * (entrada.PorcentajeMaxEndeudamiento / 100m);
        var topeResidual = (capacidadBase + entrada.Reintegro)
            * entrada.FactorDestinoAplicado
            * (entrada.PorcentajeMaxComprometible / 100m);

        var cuotaMaxima = Math.Min(topeRatio, topeResidual);
        var topeQueManda = topeRatio <= topeResidual ? TopeQueManda.Ratio : TopeQueManda.Residual;

        var porcentajeEndeudamiento = entrada.IngresoGrupo > 0
            ? entrada.CuotaSolicitada / entrada.IngresoGrupo * 100m
            : 0m;

        return new ResultadoCapacidadPago(
            CargaActual: cargaActual,
            CapacidadBase: capacidadBase,
            TopeRatio: Math.Round(topeRatio, 2, MidpointRounding.AwayFromZero),
            TopeResidual: Math.Round(topeResidual, 2, MidpointRounding.AwayFromZero),
            CuotaMaxima: Math.Round(cuotaMaxima, 2, MidpointRounding.AwayFromZero),
            TopeQueManda: topeQueManda,
            PorcentajeEndeudamiento: Math.Round(porcentajeEndeudamiento, 4, MidpointRounding.AwayFromZero),
            BeneficioConsolidacion: entrada.Reintegro - entrada.CuotaSolicitada,
            CabeEnCapacidad: entrada.CuotaSolicitada <= cuotaMaxima);
    }
}
