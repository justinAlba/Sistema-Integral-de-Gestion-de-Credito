namespace SIGEC.API.Contracts.Evaluaciones;

/// <summary>
/// Sólo la variable Criterio del Analista (Grupo D) es manual — el resto lo resuelve el motor
/// con los datos ya archivados de capacidad de pago, buró y expediente. El código debe emparejar
/// un tramo categórico de esa variable (FAVORABLE, NEUTRO, CON_RESERVAS); CON_RESERVAS exige
/// justificación no vacía.
/// </summary>
public record EvaluarSolicitudRequest(string CriterioAnalistaCodigo, string? JustificacionCriterio);

public record DetalleEvaluacionDto(
    Guid Id,
    Guid VariableScoringId,
    string Codigo,
    string Nombre,
    char Grupo,
    string Estado,
    string? Tramo,
    decimal Puntaje,
    decimal PuntajeMaximo,
    string? MotivoNoAplica,
    string? ValorFormateado,
    string? JustificacionCalculo,
    string OrigenDatoCodigo,
    string OrigenDatoNombre,
    bool PermiteSobrescritura,
    bool FueSobrescrito,
    bool EsManual);

public record EvaluacionDto(
    Guid Id,
    string NumeroEvaluacion,
    Guid SolicitudId,
    int ModeloScoringVersion,
    int PoliticaCreditoVersion,
    string Estado,
    decimal PuntajeObtenido,
    decimal MaximoAplicable,
    decimal Porcentaje,
    int VariablesResueltas,
    int VariablesAplicables,
    bool Aprobado,
    bool PermiteAprobacionAutomatica,
    string? BandaRiesgo,
    string? DecisionBanda,
    DateTime FechaApertura,
    DateTime? FechaCierre,
    IReadOnlyList<DetalleEvaluacionDto> Detalles);
