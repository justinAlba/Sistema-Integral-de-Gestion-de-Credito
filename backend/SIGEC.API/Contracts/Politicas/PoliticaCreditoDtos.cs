namespace SIGEC.API.Contracts.Politicas;

public record PoliticaCreditoDto(
    Guid Id,
    int NumeroVersion,
    bool EsVigente,
    decimal UmbralAprobacion,
    decimal MinimoBaseEvaluable,
    decimal PorcentajeMaxEndeudamiento,
    decimal PorcentajeMaxComprometible,
    decimal FactorDestinoMaximo,
    decimal FactorDestinoMinimo,
    decimal FactorCapacidadBase,
    decimal AjusteFactorAprecioGarantia,
    decimal AjusteFactorProductivo,
    decimal AjusteFactorGastosRecurrentes,
    decimal AjusteFactorConsume,
    decimal AjusteFactorDiscrecional,
    int VigenciaBuroDias,
    DateTime FechaVigenciaDesde,
    DateTime? FechaVigenciaHasta);

/// <summary>
/// "Editar" la política crea una versión nueva y archiva la anterior — nunca se muta una versión
/// ya usada por evaluaciones existentes. El motivo queda como registro de auditoría de por qué
/// cambió el criterio de la cooperativa. Los seis campos de <c>Factor*</c>/<c>AjusteFactor*</c>
/// gobiernan la fórmula que deriva <c>DestinoCredito.FactorCapacidad</c> — ver
/// <c>CalculadoraFactorCapacidadDestino</c>.
/// </summary>
public record CrearVersionPoliticaCreditoRequest(
    decimal UmbralAprobacion,
    decimal MinimoBaseEvaluable,
    decimal PorcentajeMaxEndeudamiento,
    decimal PorcentajeMaxComprometible,
    decimal FactorDestinoMaximo,
    decimal FactorDestinoMinimo,
    decimal FactorCapacidadBase,
    decimal AjusteFactorAprecioGarantia,
    decimal AjusteFactorProductivo,
    decimal AjusteFactorGastosRecurrentes,
    decimal AjusteFactorConsume,
    decimal AjusteFactorDiscrecional,
    int VigenciaBuroDias,
    string Motivo);
