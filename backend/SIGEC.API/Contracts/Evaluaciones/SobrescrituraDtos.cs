namespace SIGEC.API.Contracts.Evaluaciones;

/// <summary>El tramo debe pertenecer a la misma variable que el detalle que se sobrescribe.</summary>
public record SobrescribirDetalleRequest(Guid TramoAsignadoId, string Justificacion);

public record SobrescrituraDto(
    Guid Id,
    Guid DetalleEvaluacionId,
    string? TramoOriginal,
    string TramoAsignado,
    decimal PuntajeOriginal,
    decimal PuntajeAsignado,
    string Justificacion,
    DateTime FechaSobrescritura);
