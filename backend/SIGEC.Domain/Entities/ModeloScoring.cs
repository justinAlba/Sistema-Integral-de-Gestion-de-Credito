using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>Versión del modelo de evaluación de capacidad de pago.</summary>
public class ModeloScoring
{
    public Guid Id { get; set; }

    public int NumeroVersion { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public EstadoModeloScoring Estado { get; set; } = EstadoModeloScoring.Borrador;

    /// <summary>Sólo un modelo puede estar en 1. Índice único filtrado.</summary>
    public bool EsVigente { get; set; }

    /// <summary>Suma declarada de los máximos de grupo. Se valida contra la suma real al publicar.</summary>
    public decimal PuntajeMaximoTotal { get; set; } = 100;

    public DateTime? FechaPublicacion { get; set; }
    public DateTime? FechaArchivado { get; set; }

    /// <summary>Qué cambió respecto de la versión anterior.</summary>
    public string? Notas { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public ICollection<GrupoIndicador> GruposIndicador { get; set; } = new List<GrupoIndicador>();
    public ICollection<VariableScoring> VariablesScoring { get; set; } = new List<VariableScoring>();
    public ICollection<BandaRiesgo> BandasRiesgo { get; set; } = new List<BandaRiesgo>();
}
