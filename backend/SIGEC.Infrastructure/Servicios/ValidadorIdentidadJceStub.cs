using SIGEC.Domain.Interfaces;

namespace SIGEC.Infrastructure.Servicios;

/// <summary>
/// Stub de Fase 10 — implementa el contrato sin llamar a la JCE real (docs/PLAN-Motor-
/// Capacidad-Pago.md § "7. Validación de cédula (JCE)": "sin desarrollar la conexión real").
/// Siempre responde vigente: el propósito de esta fase es el validador local del dígito
/// verificador (matemática pura, bloqueante) y dejar el contrato listo para conectar la
/// integración real sin tocar el resto del sistema — no simular escenarios de fraude, que sí
/// hace <see cref="BuroSimulado"/> para el buró porque ahí el score determinista importa
/// para el motor de scoring. Aquí no hay motor que dependa del resultado más allá del booleano.
/// </summary>
public class ValidadorIdentidadJceStub : IValidadorIdentidadJce
{
    public Task<RespuestaJce> ConsultarAsync(string numeroCedula, CancellationToken cancellationToken) =>
        Task.FromResult(new RespuestaJce(true, $"{{\"cedula\":\"{numeroCedula}\",\"estado\":\"VIGENTE\",\"stub\":true}}"));
}
