using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Servicios;

namespace SIGEC.Tests;

/// <summary>
/// Motor puro de scoring — no tenía cobertura directa (sólo se ejercitaba indirectamente vía
/// EvaluarSolicitudHandler, que necesita base de datos). Cubre el camino de siempre (tramos por
/// rango/categórico, NoAplica, Ausente, SinEspecificar) y el camino nuevo de
/// <c>ValorVariable.PuntajeDirecto</c> (destinos de crédito puntuando directo desde su catálogo,
/// sin pasar por TramoScoring — ver la nota de FINALIDAD en EvaluarSolicitudHandler).
/// </summary>
public class MotorScoringTests
{
    private static GrupoIndicador Grupo(char letra = 'A', decimal puntajeMaximo = 35) =>
        new() { Id = Guid.NewGuid(), Letra = letra, PuntajeMaximo = puntajeMaximo, Orden = 1 };

    private static VariableScoring VariableNumerica(
        string codigo, decimal puntajeMaximo, GrupoIndicador? grupo = null, bool activa = true) => new()
    {
        Id = Guid.NewGuid(),
        Codigo = codigo,
        Nombre = codigo,
        PuntajeMaximo = puntajeMaximo,
        TipoDato = TipoDatoVariable.Numerico,
        Activa = activa,
        Orden = 1,
        GrupoIndicador = grupo ?? Grupo(),
        Tramos =
        [
            new TramoScoring { Id = Guid.NewGuid(), Tipo = TipoTramo.Rango, LimiteInferior = 0, LimiteSuperior = 33, Etiqueta = "Buena", Puntaje = 20, Orden = 1 },
            new TramoScoring { Id = Guid.NewGuid(), Tipo = TipoTramo.Rango, LimiteInferior = 33, LimiteSuperior = null, Etiqueta = "Deficiente", Puntaje = 0, Orden = 2 },
        ],
    };

    private static VariableScoring VariableCategorica(
        string codigo, decimal puntajeMaximo, IEnumerable<(string valor, string etiqueta, decimal puntaje)> tramos, GrupoIndicador? grupo = null) => new()
    {
        Id = Guid.NewGuid(),
        Codigo = codigo,
        Nombre = codigo,
        PuntajeMaximo = puntajeMaximo,
        TipoDato = TipoDatoVariable.Categorico,
        Activa = true,
        Orden = 1,
        GrupoIndicador = grupo ?? Grupo(),
        Tramos = tramos.Select((t, i) => new TramoScoring
        {
            Id = Guid.NewGuid(), Tipo = TipoTramo.Categorico, ValorCategorico = t.valor, Etiqueta = t.etiqueta, Puntaje = t.puntaje, Orden = i + 1,
        }).ToList(),
    };

    // ---- Camino de siempre: resolución por tramo --------------------------------------------

    [Fact]
    public void Evaluar_ValorNumericoDentroDelPrimerTramo_ResuelveConSuPuntaje()
    {
        var variable = VariableNumerica("CUOTA_INGRESOS", 20);
        var valores = new Dictionary<string, ValorVariable> { ["CUOTA_INGRESOS"] = new("CUOTA_INGRESOS", true, null, 15m, null, "15%", null) };

        var resultado = MotorScoring.Evaluar([variable], valores);

        var detalle = Assert.Single(resultado.Detalles);
        Assert.Equal(EstadoResolucionVariable.Resuelta, detalle.Estado);
        Assert.Equal("Buena", detalle.EtiquetaTramo);
        Assert.Equal(20m, detalle.Puntaje);
    }

    [Fact]
    public void Evaluar_ValorCategoricoConMatchExacto_ResuelveConSuPuntaje()
    {
        var variable = VariableCategorica("FINALIDAD", 4, [("SOLAR", "Adquisición de solar", 4), ("VIAJE", "Viaje", 0)]);
        var valores = new Dictionary<string, ValorVariable> { ["FINALIDAD"] = new("FINALIDAD", true, null, null, "SOLAR", "Adquisición de solar / terreno", null) };

        var resultado = MotorScoring.Evaluar([variable], valores);

        var detalle = Assert.Single(resultado.Detalles);
        Assert.Equal(EstadoResolucionVariable.Resuelta, detalle.Estado);
        Assert.Equal(4m, detalle.Puntaje);
    }

    [Fact]
    public void Evaluar_ValorCategoricoSinTramoQueEmpareje_QuedaAusenteNoRompe()
    {
        // Un Codigo de catálogo que no tiene tramo configurado: Ausente, 0 pts, sigue en el
        // denominador — nunca una excepción. Es exactamente el riesgo que corre "registrar un
        // destino nuevo sin agregarle tramo" bajo el mecanismo viejo (categórico puro).
        var variable = VariableCategorica("FINALIDAD", 4, [("SOLAR", "Adquisición de solar", 4)]);
        var valores = new Dictionary<string, ValorVariable> { ["FINALIDAD"] = new("FINALIDAD", true, null, null, "DESTINO_NUEVO", "Destino nuevo", null) };

        var resultado = MotorScoring.Evaluar([variable], valores);

        var detalle = Assert.Single(resultado.Detalles);
        Assert.Equal(EstadoResolucionVariable.Ausente, detalle.Estado);
        Assert.Equal(0m, detalle.Puntaje);
        Assert.Equal(4m, detalle.PuntajeMaximo);
    }

    [Fact]
    public void Evaluar_NoAplica_NoPuntuaYQuedaFueraDelDenominador()
    {
        var variable = VariableNumerica("VALOR_INICIAL", 5);
        var valores = new Dictionary<string, ValorVariable> { ["VALOR_INICIAL"] = new("VALOR_INICIAL", false, "El producto no admite inicial.", null, null, null, null) };

        var resultado = MotorScoring.Evaluar([variable], valores);

        Assert.Equal(EstadoResolucionVariable.NoAplica, resultado.Detalles[0].Estado);
        Assert.Equal(0, resultado.MaximoAplicable);
        Assert.Equal(0, resultado.VariablesAplicables);
    }

    [Fact]
    public void Evaluar_VariableSinResolverPorElLlamador_QuedaSinEspecificarNoInventaValor()
    {
        var variable = VariableNumerica("CUOTA_INGRESOS", 20);

        var resultado = MotorScoring.Evaluar([variable], new Dictionary<string, ValorVariable>());

        Assert.Equal(EstadoResolucionVariable.SinEspecificar, resultado.Detalles[0].Estado);
    }

    [Fact]
    public void Evaluar_VariableInactiva_NoApareceEnLosDetalles()
    {
        var variable = VariableNumerica("PATRIMONIO_NETO", 5, activa: false);
        var valores = new Dictionary<string, ValorVariable> { ["PATRIMONIO_NETO"] = new("PATRIMONIO_NETO", true, null, 100m, null, "100", null) };

        var resultado = MotorScoring.Evaluar([variable], valores);

        Assert.Empty(resultado.Detalles);
    }

    [Fact]
    public void Evaluar_SumaSoloResueltaYAusente_ElPorcentajeIgnoraNoAplicaYSinEspecificar()
    {
        var grupo = Grupo();
        var resuelta = VariableNumerica("A", 10, grupo); // resuelve "Buena" = 20pts, pero PuntajeMaximo aquí es 10
        var noAplica = VariableNumerica("B", 10, grupo);
        var variables = new[] { resuelta, noAplica };
        var valores = new Dictionary<string, ValorVariable>
        {
            ["A"] = new("A", true, null, 10m, null, "10", null),
            ["B"] = new("B", false, "no aplica", null, null, null, null),
        };

        var resultado = MotorScoring.Evaluar(variables, valores);

        // Sólo "A" (Resuelta) entra en el denominador — "B" (NoAplica) queda afuera.
        Assert.Equal(10, resultado.MaximoAplicable);
        Assert.Equal(1, resultado.VariablesAplicables);
    }

    // ---- Camino nuevo: PuntajeDirecto (catálogo, no tramo) -----------------------------------

    [Fact]
    public void Evaluar_ConPuntajeDirecto_ResuelveSinConsultarTramos()
    {
        // Variable categórica sin ningún tramo cargado: si el motor intentara resolver por
        // tramo, daría Ausente. Con PuntajeDirecto no llega a intentarlo.
        var variable = VariableCategorica("FINALIDAD", 4, []);
        var valores = new Dictionary<string, ValorVariable>
        {
            ["FINALIDAD"] = new("FINALIDAD", true, null, null, "DESTINO_NUEVO", "Destino nuevo", null, PuntajeDirecto: 3m),
        };

        var resultado = MotorScoring.Evaluar([variable], valores);

        var detalle = Assert.Single(resultado.Detalles);
        Assert.Equal(EstadoResolucionVariable.Resuelta, detalle.Estado);
        Assert.Null(detalle.TramoScoringId);
        Assert.Equal(3m, detalle.Puntaje);
        Assert.Equal("Destino nuevo", detalle.EtiquetaTramo);
    }

    [Fact]
    public void Evaluar_ConPuntajeDirectoPorEncimaDelMaximo_LoAcotaAlPuntajeMaximoDeLaVariable()
    {
        var variable = VariableCategorica("FINALIDAD", 4, []);
        var valores = new Dictionary<string, ValorVariable>
        {
            ["FINALIDAD"] = new("FINALIDAD", true, null, null, "X", "X", null, PuntajeDirecto: 999m),
        };

        var resultado = MotorScoring.Evaluar([variable], valores);

        Assert.Equal(4m, resultado.Detalles[0].Puntaje);
    }

    [Fact]
    public void Evaluar_ConPuntajeDirectoNegativo_LoAcotaACero()
    {
        var variable = VariableCategorica("FINALIDAD", 4, []);
        var valores = new Dictionary<string, ValorVariable>
        {
            ["FINALIDAD"] = new("FINALIDAD", true, null, null, "X", "X", null, PuntajeDirecto: -5m),
        };

        var resultado = MotorScoring.Evaluar([variable], valores);

        Assert.Equal(0m, resultado.Detalles[0].Puntaje);
    }

    [Fact]
    public void Evaluar_PuntajeDirectoNuloPorDefecto_NoAlteraElComportamientoDeSiempre()
    {
        // Sin pasar PuntajeDirecto (positional, como construyen todas las demás variables de
        // EvaluarSolicitudHandler salvo FINALIDAD): sigue resolviendo por tramo, igual que
        // siempre. Regresión explícita del cambio aditivo al record.
        var variable = VariableNumerica("SCORE_CREDITO", 12);
        var valorSinNombrar = new ValorVariable("SCORE_CREDITO", true, null, 10m, null, "10", null);

        var resultado = MotorScoring.Evaluar([variable], new Dictionary<string, ValorVariable> { ["SCORE_CREDITO"] = valorSinNombrar });

        Assert.Equal(EstadoResolucionVariable.Resuelta, resultado.Detalles[0].Estado);
        Assert.Equal(20m, resultado.Detalles[0].Puntaje); // tramo "Buena" (0-33) de VariableNumerica
        Assert.NotNull(resultado.Detalles[0].TramoScoringId);
    }

    [Fact]
    public void Evaluar_ConPuntajeDirecto_ReproduceLosMismosNumerosQueElMecanismoDeTramosViejo()
    {
        // Bloqueo de regresión de la Fase 22: los 10 destinos sembrados tenían
        // DestinoCredito.PuntajeScoring == TramoScoring.Puntaje idénticos 1:1 (ver
        // SeedData.DestinosCredito() vs SeedData.TramosScoring() § FINALIDAD). Reproduce dos
        // casos extremos (máximo y mínimo del grupo) para dejar constancia de que el swap de
        // mecanismo no le cambió el número a ninguna evaluación existente.
        var variableConTramos = VariableCategorica("FINALIDAD", 4,
        [
            ("SOLAR", "Adquisición de solar / terreno", 4),
            ("VIAJE", "Viaje / vacaciones", 0),
        ]);
        var variableConPuntajeDirecto = VariableCategorica("FINALIDAD", 4, []);

        var porTramo = MotorScoring.Evaluar([variableConTramos], new Dictionary<string, ValorVariable>
        {
            ["FINALIDAD"] = new("FINALIDAD", true, null, null, "SOLAR", "Adquisición de solar / terreno", null),
        });
        var porCatalogo = MotorScoring.Evaluar([variableConPuntajeDirecto], new Dictionary<string, ValorVariable>
        {
            ["FINALIDAD"] = new("FINALIDAD", true, null, null, "SOLAR", "Adquisición de solar / terreno", null, PuntajeDirecto: 4m),
        });
        Assert.Equal(porTramo.Detalles[0].Puntaje, porCatalogo.Detalles[0].Puntaje);

        var porTramoViaje = MotorScoring.Evaluar([variableConTramos], new Dictionary<string, ValorVariable>
        {
            ["FINALIDAD"] = new("FINALIDAD", true, null, null, "VIAJE", "Viaje / vacaciones", null),
        });
        var porCatalogoViaje = MotorScoring.Evaluar([variableConPuntajeDirecto], new Dictionary<string, ValorVariable>
        {
            ["FINALIDAD"] = new("FINALIDAD", true, null, null, "VIAJE", "Viaje / vacaciones", null, PuntajeDirecto: 0m),
        });
        Assert.Equal(porTramoViaje.Detalles[0].Puntaje, porCatalogoViaje.Detalles[0].Puntaje);
    }
}
