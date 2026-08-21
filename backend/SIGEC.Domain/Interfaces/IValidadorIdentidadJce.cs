namespace SIGEC.Domain.Interfaces;

/// <summary>
/// Puerto hacia la Junta Central Electoral. El validador local del dígito verificador
/// (<see cref="Servicios.ValidadorCedulaDominicana"/>) no depende de esto — es matemática pura.
/// Este contrato es sólo para la consulta de vigencia real (docs/PLAN-Motor-Capacidad-Pago.md
/// § "7. Validación de cédula (JCE)": "Contrato + stub + tabla de auditoría, sin desarrollar
/// la conexión real"). El stub de Fase 10 no llama a ningún servicio externo.
/// </summary>
public interface IValidadorIdentidadJce
{
    Task<RespuestaJce> ConsultarAsync(string numeroCedula, CancellationToken cancellationToken);
}

/// <summary><see cref="Vigente"/> es null cuando el proveedor no pudo responder (no aplica al stub).</summary>
public record RespuestaJce(bool? Vigente, string RespuestaCruda);
