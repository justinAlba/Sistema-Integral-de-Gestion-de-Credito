namespace SIGEC.Domain.Entities;

/// <summary>
/// Catálogo configurable de razones de rechazo de una solicitud (Fase 12 — Recomendación).
/// A diferencia de los catálogos base (Fase 2), éste lo administra el usuario desde la UI:
/// se puede registrar y eliminar sin desplegar código. <see cref="Solicitud.RazonRechazoId"/>
/// referencia la razón elegida; el detalle libre sigue viviendo en
/// <see cref="Solicitud.MotivoRechazo"/>.
/// </summary>
public class RazonRechazo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
