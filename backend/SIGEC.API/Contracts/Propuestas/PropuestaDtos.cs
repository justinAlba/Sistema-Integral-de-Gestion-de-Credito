namespace SIGEC.API.Contracts.Propuestas;

public record CondicionCreditoDto(Guid Id, string Tipo, decimal Monto, int PlazoMeses, decimal TasaAnual, decimal? CuotaCalculada);

public record PropuestaCreditoDto(
    Guid Id,
    Guid SolicitudId,
    Guid EvaluacionId,
    CondicionCreditoDto Solicitada,
    CondicionCreditoDto? Recomendada,
    CondicionCreditoDto? Aprobada,
    string? MotivoRecomendacion,
    string RespuestaAnalista,
    DateTime FechaPropuesta);

public record ResponderPropuestaRequest(string Respuesta, AjusteManualRequest? Ajuste);

/// <summary>Sólo se usa cuando <c>Respuesta = "AjustoAMano"</c>.</summary>
public record AjusteManualRequest(decimal Monto, int PlazoMeses, decimal TasaAnual);
