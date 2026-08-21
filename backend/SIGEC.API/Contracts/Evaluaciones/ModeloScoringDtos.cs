namespace SIGEC.API.Contracts.Evaluaciones;

public record TramoScoringDto(Guid Id, string Etiqueta, decimal Puntaje, decimal? LimiteInferior, decimal? LimiteSuperior, string? ValorCategorico, int Orden);

public record VariableScoringDto(
    Guid Id, string Codigo, string Nombre, string? Descripcion, decimal PuntajeMaximo,
    string TipoResolucion, string TipoDato, string? UnidadNatural, string ReglaAplicabilidad,
    bool PermiteSobrescritura, bool Activa, int Orden, IReadOnlyList<TramoScoringDto> Tramos);

public record GrupoIndicadorDto(Guid Id, char Letra, decimal PuntajeMaximo, string? Descripcion, int Orden, IReadOnlyList<VariableScoringDto> Variables);

public record BandaRiesgoDto(Guid Id, string Nombre, decimal PorcentajeDesde, decimal PorcentajeHasta, string Decision, string? Color);

public record ModeloScoringDto(
    Guid Id, int NumeroVersion, string Nombre, string Estado, bool EsVigente, decimal PuntajeMaximoTotal,
    string? Notas, DateTime FechaCreacion, DateTime? FechaPublicacion,
    IReadOnlyList<GrupoIndicadorDto> Grupos, IReadOnlyList<BandaRiesgoDto> Bandas);

/// <summary>Fila del historial — sin el árbol completo de grupos/variables/tramos.</summary>
public record ModeloScoringResumenDto(
    Guid Id, int NumeroVersion, string Nombre, string Estado, bool EsVigente,
    string? Notas, DateTime FechaCreacion, DateTime? FechaPublicacion);

// ────────────────────────────────────────────────────────────────────────────
// Edición — "editar" crea una versión nueva y archiva la vigente, igual que
// PoliticaCredito. No se pueden agregar ni quitar variables ni grupos, ni
// cambiar su Código/OrigenDato/TipoResolucion/TipoDato/ReglaAplicabilidad: esos
// campos están cableados a mano en el motor (MotorScoring/EvaluarSolicitudHandler)
// y cambiarlos aquí rompería la evaluación en silencio. Lo que sí es seguro de
// tunear desde esta pantalla es el peso de cada variable/grupo, sus tramos, y
// las bandas de riesgo — que es exactamente lo que promete "Configuración del
// modelo de scoring" en Administración.
// ────────────────────────────────────────────────────────────────────────────

public record TramoScoringEditRequest(
    int Tipo, decimal? LimiteInferior, decimal? LimiteSuperior, string? ValorCategorico, string Etiqueta, decimal Puntaje, int Orden);

public record VariableScoringEditRequest(
    string Codigo, decimal PuntajeMaximo, string? Descripcion, string? UnidadNatural,
    bool PermiteSobrescritura, bool Activa, IReadOnlyList<TramoScoringEditRequest> Tramos);

public record GrupoIndicadorEditRequest(char Letra, decimal PuntajeMaximo, string? Descripcion);

public record BandaRiesgoEditRequest(string Nombre, decimal PorcentajeDesde, decimal PorcentajeHasta, int Decision, string? Color);

public record CrearVersionModeloScoringRequest(
    string Notas,
    IReadOnlyList<GrupoIndicadorEditRequest> Grupos,
    IReadOnlyList<VariableScoringEditRequest> Variables,
    IReadOnlyList<BandaRiesgoEditRequest> Bandas);
