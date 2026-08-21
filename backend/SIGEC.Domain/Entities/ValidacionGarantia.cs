namespace SIGEC.Domain.Entities;

/// <summary>
/// Validación bloqueante previa al desembolso: confirma que la garantía
/// existe, su tasación está vigente, cubre el monto y su documentación está
/// completa. <see cref="Aprobada"/> es la conjunción de las cuatro.
/// </summary>
public class ValidacionGarantia
{
    public Guid Id { get; set; }

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public Guid GarantiaId { get; set; }
    public Garantia Garantia { get; set; } = null!;

    public bool Existe { get; set; }
    public bool TasacionVigente { get; set; }
    public bool CubreMonto { get; set; }
    public bool DocumentacionCompleta { get; set; }
    public bool Aprobada { get; set; }
    public string? Observaciones { get; set; }

    public Guid? UsuarioValidacionId { get; set; }
    public Usuario? UsuarioValidacion { get; set; }
    public DateTime FechaValidacion { get; set; } = DateTime.UtcNow;

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
