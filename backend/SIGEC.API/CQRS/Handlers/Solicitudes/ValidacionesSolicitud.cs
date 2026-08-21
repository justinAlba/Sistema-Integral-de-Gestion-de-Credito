using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

/// <summary>
/// Validaciones compartidas entre Crear/ActualizarSolicitudHandler. Separado de
/// PermisosSolicitud porque esto no es control de acceso — es completitud de datos.
/// </summary>
public static class ValidacionesSolicitud
{
    /// <summary>
    /// Todo relacionado que computa ingreso (título, codeudor, cónyuge…) necesita su propia
    /// ActividadEconomica — igual que el titular. Ver docs/PLAN-SOLICITUD-PRESTAMO-desde-Advansys.md.
    /// </summary>
    public static async Task ExigirActividadEconomicaDeRelacionadosAsync(
        SigecDbContext db, IEnumerable<RelacionadoSolicitudRequest> relacionados, CancellationToken cancellationToken)
    {
        var clienteIds = relacionados
            .Where(r => r.ComputaIngreso)
            .Select(r => r.ClienteId)
            .Distinct()
            .ToList();

        if (clienteIds.Count == 0)
        {
            return;
        }

        var clientesConActividad = await db.ActividadesEconomicas
            .Where(a => clienteIds.Contains(a.ClienteId))
            .Select(a => a.ClienteId)
            .ToListAsync(cancellationToken);

        // Except(), no un sentinel: comparar contra Guid.Empty asumiría que ningún ClienteId real
        // puede ser Guid.Empty — cierto hoy, pero no algo que este método deba tener que asumir.
        var faltantes = clienteIds.Except(clientesConActividad).ToList();
        if (faltantes.Count > 0)
        {
            throw new ActividadEconomicaFaltanteException(faltantes[0]);
        }
    }
}
