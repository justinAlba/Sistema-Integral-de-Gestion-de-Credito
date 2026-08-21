namespace SIGEC.Domain.Entities;

/// <summary>
/// Cosolicitante de una solicitud (titular, codeudor, fiador, aval, cónyuge…).
/// Reemplaza a "Codeudores" del modelo anterior. <see cref="EsTitular"/> es un
/// BIT explícito (no se deriva del catálogo <see cref="TipoRelacionado"/>) y
/// sostiene el índice único filtrado "un solo titular por solicitud".
/// </summary>
public class RelacionadoSolicitud
{
    public Guid Id { get; set; }

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int TipoRelacionadoId { get; set; }
    public TipoRelacionado TipoRelacionado { get; set; } = null!;

    public bool EsTitular { get; set; }
    public bool ComputaIngreso { get; set; } = true;
    public decimal? IngresoReconocido { get; set; }
    public string? JustificacionIngreso { get; set; }
    public int Orden { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
