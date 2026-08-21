using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Common;
using SIGEC.API.CQRS.Queries.Clientes;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Clientes;

/// <summary>
/// Único consumidor de HistorialCambio hasta ahora (el que escribe MarcarSospechosoHandler) —
/// filtra por EntidadTipo="Cliente" porque este endpoint cuelga de ClientesController; cuando
/// Prestamo/Seguro empiecen a escribir aquí también, este mismo query sirve sin cambios (sólo
/// cambia el EntidadTipo del filtro).
/// </summary>
public class ObtenerHistorialClienteHandler : IRequestHandler<ObtenerHistorialClienteQuery, IReadOnlyList<HistorialCambioDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerHistorialClienteHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<HistorialCambioDto>> Handle(ObtenerHistorialClienteQuery request, CancellationToken cancellationToken)
    {
        var historial = await _db.HistorialCambios
            .AsNoTracking()
            .Where(h => h.EntidadTipo == nameof(Cliente) && h.EntidadId == request.ClienteId)
            .OrderByDescending(h => h.Fecha)
            .ToListAsync(cancellationToken);

        return historial.Select(h => h.ToDto()).ToList();
    }
}
