namespace SIGEC.Domain.Entities;

/// <summary>
/// Auditoría genérica de cambios (quién cambió qué campo de qué entidad, de qué valor a qué
/// valor, cuándo y por qué). Reemplaza el patrón de Advansys de clonar cada tabla mutable en una
/// tabla "histórico" paralela con las mismas 50+ columnas (PR_CAMB, PR_PRHS) — aquí es una sola
/// tabla genérica por <see cref="EntidadTipo"/>/<see cref="EntidadId"/>. Primer consumidor:
/// <see cref="Cliente.EnListaSospechosos"/>.
/// </summary>
public class HistorialCambio
{
    public Guid Id { get; set; }

    /// <summary>Nombre de la entidad de dominio, p. ej. "Cliente", "Prestamo", "Seguro".</summary>
    public string EntidadTipo { get; set; } = string.Empty;
    public Guid EntidadId { get; set; }

    public string Campo { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public string? Motivo { get; set; }
}
