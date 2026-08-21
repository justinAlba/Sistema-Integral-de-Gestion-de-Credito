using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Clientes;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Clientes;

/// <summary>
/// Puente entre <see cref="ClasificadorSituacionLaboral"/> (puro, sólo conoce el código de
/// catálogo) y la BD real (necesita el Id del catálogo sembrado). Compartido entre crear y
/// actualizar cliente para no duplicar la consulta.
/// </summary>
public static class ResolutorSituacionLaboral
{
    public static async Task<int?> ResolverIdAsync(SigecDbContext db, ActividadEconomicaRequest? request, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return null;
        }

        var codigo = ClasificadorSituacionLaboral.ClasificarParaScoring(
            request.TipoSituacionLaboral, request.FechaIngresoEmpleo, DateOnly.FromDateTime(DateTime.UtcNow));

        var catalogo = await db.Set<Domain.Entities.SituacionLaboralCatalogo>()
            .FirstAsync(s => s.Codigo == codigo, cancellationToken);

        return catalogo.Id;
    }
}
