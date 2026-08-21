using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Interfaces;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Identidad;

/// <summary>
/// Fase 10 — validador local (bloqueante, matemática pura) + stub JCE (no bloqueante todavía:
/// el contrato existe, la integración real no). Compartido entre el endpoint standalone de
/// identidad y el alta de cliente, para que "bloquea si la cédula no está vigente" (docs/PLAN-
/// Motor-Capacidad-Pago.md § 7) sea una sola implementación, no dos que puedan divergir.
/// Registra el intento SIEMPRE, exitoso o no (docs/DICCIONARIO-DATOS.md § 24: "Se registra
/// cada intento, no sólo el exitoso").
/// </summary>
public class ValidacionCedulaService
{
    private readonly SigecDbContext _db;
    private readonly IValidadorIdentidadJce _jce;

    public ValidacionCedulaService(SigecDbContext db, IValidadorIdentidadJce jce)
    {
        _db = db;
        _jce = jce;
    }

    /// <summary>Lanza <see cref="CedulaInvalidaException"/> si el dígito verificador no cuadra — antes de tocar la JCE.</summary>
    public async Task<ValidacionCedula> ValidarYRegistrarAsync(string numeroCedula, Guid? clienteId, CancellationToken cancellationToken)
    {
        var digitoValido = ValidadorCedulaDominicana.EsValida(numeroCedula);

        if (!digitoValido)
        {
            var registroInvalido = new ValidacionCedula
            {
                ClienteId = clienteId,
                NumeroCedula = numeroCedula,
                DigitoVerificadorValido = false,
                ConsultaJceRealizada = false,
                VigenteEnJce = null,
                Proveedor = "LOCAL",
                FechaConsulta = DateTime.UtcNow,
            };
            _db.Set<ValidacionCedula>().Add(registroInvalido);
            await _db.SaveChangesAsync(cancellationToken);

            throw new CedulaInvalidaException(numeroCedula);
        }

        var respuestaJce = await _jce.ConsultarAsync(numeroCedula, cancellationToken);

        var registro = new ValidacionCedula
        {
            ClienteId = clienteId,
            NumeroCedula = numeroCedula,
            DigitoVerificadorValido = true,
            ConsultaJceRealizada = true,
            VigenteEnJce = respuestaJce.Vigente,
            RespuestaCruda = respuestaJce.RespuestaCruda,
            Proveedor = "JCE",
            FechaConsulta = DateTime.UtcNow,
        };
        _db.Set<ValidacionCedula>().Add(registro);
        await _db.SaveChangesAsync(cancellationToken);

        return registro;
    }
}
