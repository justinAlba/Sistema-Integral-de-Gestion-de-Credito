using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Servicios;

/// <summary>
/// Valor crudo de una variable, ya resuelto por el llamador (la capa de aplicación es quien
/// sabe leer capacidad de pago, buró, expediente, etc.). Este servicio no toca EF ni HTTP:
/// sólo sabe convertir un valor crudo en puntos usando los tramos configurados del modelo.
/// </summary>
/// <param name="PuntajeDirecto">
/// Puntaje ya resuelto por el llamador, al margen de los tramos del modelo — para variables
/// cuyo puntaje vive en un catálogo administrable en vez de en <c>TramoScoring</c> (p. ej.
/// FINALIDAD lee <c>DestinoCredito.PuntajeScoring</c>: registrar un destino nuevo lo deja
/// puntuando de inmediato, sin editar el modelo de scoring aparte). Si no es null, el motor
/// omite <see cref="MotorScoring"/> la resolución por tramo para esa variable y usa este valor
/// directo, acotado a <c>[0, PuntajeMaximo]</c> de la variable. Null (el default) preserva el
/// comportamiento de siempre — todas las demás variables no lo tocan.
/// </param>
public record ValorVariable(
    string Codigo,
    bool Aplica,
    string? MotivoNoAplica,
    decimal? ValorNumerico,
    string? ValorCategorico,
    string? ValorFormateado,
    string? JustificacionCalculo,
    decimal? PuntajeDirecto = null);

public record ResultadoVariable(
    Guid VariableScoringId,
    string Codigo,
    EstadoResolucionVariable Estado,
    Guid? TramoScoringId,
    string? EtiquetaTramo,
    decimal Puntaje,
    decimal PuntajeMaximo,
    string? MotivoNoAplica,
    string? ValorFormateado,
    string? JustificacionCalculo);

public record ResultadoEvaluacion(
    IReadOnlyList<ResultadoVariable> Detalles,
    decimal PuntajeObtenido,
    decimal MaximoAplicable,
    decimal Porcentaje,
    int VariablesResueltas,
    int VariablesAplicables);

/// <summary>
/// Motor puro de scoring: recibe las variables del modelo (con sus tramos ya cargados) y el
/// valor crudo de cada una, y resuelve tramo + puntos. La aplicabilidad la decide el llamador
/// (regla de negocio evaluada contra los datos reales), nunca este servicio ni el analista.
/// </summary>
public static class MotorScoring
{
    public static ResultadoEvaluacion Evaluar(IEnumerable<VariableScoring> variables, IReadOnlyDictionary<string, ValorVariable> valores)
    {
        var detalles = new List<ResultadoVariable>();

        foreach (var variable in variables.Where(v => v.Activa).OrderBy(v => v.GrupoIndicador.Orden).ThenBy(v => v.Orden))
        {
            if (!valores.TryGetValue(variable.Codigo, out var valor))
            {
                // Variable del modelo sin resolver por el llamador: se registra como pendiente,
                // no se inventa un valor.
                detalles.Add(new ResultadoVariable(
                    variable.Id, variable.Codigo, EstadoResolucionVariable.SinEspecificar,
                    null, null, 0, variable.PuntajeMaximo, null, null, null));
                continue;
            }

            if (!valor.Aplica)
            {
                detalles.Add(new ResultadoVariable(
                    variable.Id, variable.Codigo, EstadoResolucionVariable.NoAplica,
                    null, null, 0, variable.PuntajeMaximo, valor.MotivoNoAplica, valor.ValorFormateado, valor.JustificacionCalculo));
                continue;
            }

            if (valor.PuntajeDirecto is not null)
            {
                var puntajeDirecto = Math.Clamp(valor.PuntajeDirecto.Value, 0, variable.PuntajeMaximo);
                detalles.Add(new ResultadoVariable(
                    variable.Id, variable.Codigo, EstadoResolucionVariable.Resuelta,
                    null, valor.ValorFormateado, puntajeDirecto, variable.PuntajeMaximo, null,
                    valor.ValorFormateado, valor.JustificacionCalculo));
                continue;
            }

            var tramo = ResolverTramo(variable, valor);
            if (tramo is null)
            {
                // Aplica, pero no hay dato o no cae en ningún tramo: Ausente, 0 pts, penaliza
                // pero sigue en el denominador.
                detalles.Add(new ResultadoVariable(
                    variable.Id, variable.Codigo, EstadoResolucionVariable.Ausente,
                    null, null, 0, variable.PuntajeMaximo, "Sin dato o fuera de los tramos configurados.",
                    valor.ValorFormateado, valor.JustificacionCalculo));
                continue;
            }

            detalles.Add(new ResultadoVariable(
                variable.Id, variable.Codigo, EstadoResolucionVariable.Resuelta,
                tramo.Id, tramo.Etiqueta, tramo.Puntaje, variable.PuntajeMaximo, null,
                valor.ValorFormateado, valor.JustificacionCalculo));
        }

        var resueltas = detalles.Where(d => d.Estado is EstadoResolucionVariable.Resuelta or EstadoResolucionVariable.Ausente).ToList();
        var puntajeObtenido = resueltas.Sum(d => d.Puntaje);
        var maximoAplicable = resueltas.Sum(d => d.PuntajeMaximo);
        var porcentaje = maximoAplicable == 0 ? 0 : Math.Round(puntajeObtenido / maximoAplicable * 100, 2);

        return new ResultadoEvaluacion(
            detalles, puntajeObtenido, maximoAplicable, porcentaje,
            detalles.Count(d => d.Estado == EstadoResolucionVariable.Resuelta), resueltas.Count);
    }

    private static TramoScoring? ResolverTramo(VariableScoring variable, ValorVariable valor)
    {
        var tramosOrdenados = variable.Tramos.OrderBy(t => t.Orden);

        if (variable.TipoDato == TipoDatoVariable.Categorico)
        {
            return valor.ValorCategorico is null
                ? null
                : tramosOrdenados.FirstOrDefault(t => string.Equals(t.ValorCategorico, valor.ValorCategorico, StringComparison.OrdinalIgnoreCase));
        }

        if (valor.ValorNumerico is null)
        {
            return null;
        }

        var v = valor.ValorNumerico.Value;
        return tramosOrdenados.FirstOrDefault(t =>
            (t.LimiteInferior is null || v >= t.LimiteInferior) &&
            (t.LimiteSuperior is null || v < t.LimiteSuperior));
    }
}
