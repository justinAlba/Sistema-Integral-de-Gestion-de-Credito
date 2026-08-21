using SIGEC.API.Contracts.Politicas;
using SIGEC.Domain.Entities;

namespace SIGEC.API.CQRS.Handlers.Politicas;

internal static class PoliticaCreditoMapper
{
    public static PoliticaCreditoDto MapearDto(PoliticaCredito p) => new(
        p.Id, p.NumeroVersion, p.EsVigente,
        p.UmbralAprobacion, p.MinimoBaseEvaluable, p.PorcentajeMaxEndeudamiento, p.PorcentajeMaxComprometible,
        p.FactorDestinoMaximo, p.FactorDestinoMinimo, p.FactorCapacidadBase,
        p.AjusteFactorAprecioGarantia, p.AjusteFactorProductivo, p.AjusteFactorGastosRecurrentes,
        p.AjusteFactorConsume, p.AjusteFactorDiscrecional,
        p.VigenciaBuroDias, p.FechaVigenciaDesde, p.FechaVigenciaHasta);
}
