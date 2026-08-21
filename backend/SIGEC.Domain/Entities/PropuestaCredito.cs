using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Cierra el ciclo de decisión de una solicitud: compara lo solicitado, lo
/// recomendado por el motor y lo finalmente aprobado por el analista.
/// </summary>
public class PropuestaCredito
{
    public Guid Id { get; set; }

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public Guid EvaluacionId { get; set; }
    public Evaluacion Evaluacion { get; set; } = null!;

    public Guid CondicionSolicitadaId { get; set; }
    public CondicionCredito CondicionSolicitada { get; set; } = null!;

    public Guid? CondicionRecomendadaId { get; set; }
    public CondicionCredito? CondicionRecomendada { get; set; }

    public Guid? CondicionAprobadaId { get; set; }
    public CondicionCredito? CondicionAprobada { get; set; }

    public string? MotivoRecomendacion { get; set; }
    public RespuestaAnalista RespuestaAnalista { get; set; } = RespuestaAnalista.Pendiente;
    public DateTime FechaPropuesta { get; set; } = DateTime.UtcNow;

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
