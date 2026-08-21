using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Handlers.ModeloScoring;

public static class ModeloScoringMapper
{
    public static ModeloScoringDto MapearDto(SIGEC.Domain.Entities.ModeloScoring modelo) => new(
        modelo.Id, modelo.NumeroVersion, modelo.Nombre, modelo.Estado.ToString(), modelo.EsVigente,
        modelo.PuntajeMaximoTotal, modelo.Notas, modelo.FechaCreacion, modelo.FechaPublicacion,
        modelo.GruposIndicador.OrderBy(g => g.Orden).Select(g => new GrupoIndicadorDto(
            g.Id, g.Letra, g.PuntajeMaximo, g.Descripcion, g.Orden,
            g.VariablesScoring.OrderBy(v => v.Orden).Select(v => new VariableScoringDto(
                v.Id, v.Codigo, v.Nombre, v.Descripcion, v.PuntajeMaximo,
                v.TipoResolucion.ToString(), v.TipoDato.ToString(), v.UnidadNatural, v.ReglaAplicabilidad.ToString(),
                v.PermiteSobrescritura, v.Activa, v.Orden,
                v.Tramos.OrderBy(t => t.Orden).Select(t => new TramoScoringDto(
                    t.Id, t.Etiqueta, t.Puntaje, t.LimiteInferior, t.LimiteSuperior, t.ValorCategorico, t.Orden)).ToList()
            )).ToList()
        )).ToList(),
        modelo.BandasRiesgo.Select(b => new BandaRiesgoDto(
            b.Id, b.Nombre, b.PorcentajeDesde, b.PorcentajeHasta, b.Decision.ToString(), b.Color)).ToList());

    public static ModeloScoringResumenDto MapearResumenDto(SIGEC.Domain.Entities.ModeloScoring modelo) => new(
        modelo.Id, modelo.NumeroVersion, modelo.Nombre, modelo.Estado.ToString(), modelo.EsVigente,
        modelo.Notas, modelo.FechaCreacion, modelo.FechaPublicacion);
}
