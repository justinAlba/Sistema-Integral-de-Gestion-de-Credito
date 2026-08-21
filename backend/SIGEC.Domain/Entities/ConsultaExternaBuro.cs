namespace SIGEC.Domain.Entities;

/// <summary>
/// Consulta de buró standalone, por cédula, sin pasar por una <see cref="Solicitud"/> ni un
/// <see cref="ConsentimientoBuro"/> — a diferencia de <see cref="ConsultaBuro"/> (Fase 4, atada
/// al flujo de originación). Sirve para que un analista busque el perfil de una persona antes
/// de abrir expediente, o fuera del proceso de crédito. Misma vigencia de 30 días que el buró
/// atado a solicitud (<c>PoliticaCredito.VigenciaBuroDias</c>), pero deduplicada por
/// <see cref="NumeroCedula"/> en vez de por cliente+solicitud.
/// </summary>
public class ConsultaExternaBuro
{
    public Guid Id { get; set; }

    public string NumeroCedula { get; set; } = string.Empty;

    /// <summary>Se rellena si ya existe expediente para esa cédula; null si es una consulta exploratoria.</summary>
    public Guid? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    /// <summary>'SIMULADO' o 'DATACREDITO'. Igual convención que <see cref="ConsultaBuro.Proveedor"/>.</summary>
    public string Proveedor { get; set; } = "SIMULADO";

    public int Score { get; set; }

    public int CantidadCuentas { get; set; }

    /// <summary>Payload íntegro del proveedor (cabecera + cuentas + comportamiento), para reprocesar sin reconsultar.</summary>
    public string? RespuestaCruda { get; set; }

    public DateTime FechaConsulta { get; set; } = DateTime.UtcNow;

    public Guid? UsuarioConsultaId { get; set; }
    public Usuario? UsuarioConsulta { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
