using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Prestamos;
using SIGEC.API.CQRS.Commands.Prestamos;
using SIGEC.API.CQRS.Queries.Prestamos;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Prestamos;

/// <summary>
/// Débito automático sobre un préstamo. Validado contra Advansys (PR_DEAU/PR_DESC — el proceso
/// de mayor volumen real de todos los analizados: docs/PLAN-SOLICITUD-PRESTAMO-desde-Advansys.md).
/// Solo la configuración vive aquí; la transacción realizada es un <see cref="Pago"/> normal con
/// <see cref="Domain.Enums.MetodoPago.DescuentoNomina"/>.
/// </summary>
public class CrearDescuentoAutomaticoHandler : IRequestHandler<CrearDescuentoAutomaticoCommand, DescuentoAutomaticoDto>
{
    private readonly SigecDbContext _db;
    public CrearDescuentoAutomaticoHandler(SigecDbContext db) => _db = db;

    public async Task<DescuentoAutomaticoDto> Handle(CrearDescuentoAutomaticoCommand request, CancellationToken cancellationToken)
    {
        var prestamoExiste = await _db.Prestamos.AnyAsync(p => p.Id == request.PrestamoId, cancellationToken);
        if (!prestamoExiste)
        {
            throw new EntidadNoEncontradaException(nameof(Prestamo), request.PrestamoId);
        }

        var datos = request.Datos;
        var descuento = new DescuentoAutomatico
        {
            PrestamoId = request.PrestamoId,
            Origen = datos.Origen,
            NombreEmpleadorOBanco = datos.NombreEmpleadorOBanco,
            NumeroCuentaOReferencia = datos.NumeroCuentaOReferencia,
            Monto = datos.Monto,
            Activo = true,
            FechaInicio = datos.FechaInicio,
            FechaFin = datos.FechaFin,
            UsuarioCreacionId = request.UsuarioId,
        };

        _db.DescuentosAutomaticos.Add(descuento);
        await _db.SaveChangesAsync(cancellationToken);

        return descuento.ToDto();
    }
}

public class DesactivarDescuentoAutomaticoHandler : IRequestHandler<DesactivarDescuentoAutomaticoCommand, DescuentoAutomaticoDto>
{
    private readonly SigecDbContext _db;
    public DesactivarDescuentoAutomaticoHandler(SigecDbContext db) => _db = db;

    public async Task<DescuentoAutomaticoDto> Handle(DesactivarDescuentoAutomaticoCommand request, CancellationToken cancellationToken)
    {
        var descuento = await _db.DescuentosAutomaticos
            .FirstOrDefaultAsync(d => d.Id == request.DescuentoId && d.PrestamoId == request.PrestamoId, cancellationToken);
        if (descuento is null)
        {
            throw new EntidadNoEncontradaException(nameof(DescuentoAutomatico), request.DescuentoId);
        }

        if (!descuento.Activo)
        {
            throw new TransicionEstadoInvalidaException(
                $"El descuento automático '{descuento.Id}' ya está inactivo.");
        }

        // CK_DescuentosAutomaticos_Fechas exige FechaFin >= FechaInicio — un descuento configurado
        // a futuro y desactivado antes de arrancar no puede cerrar "hoy" si "hoy" es anterior a su
        // propia FechaInicio; en ese caso cierra en la misma fecha de inicio (nunca llegó a correr).
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        descuento.Activo = false;
        descuento.FechaFin ??= hoy < descuento.FechaInicio ? descuento.FechaInicio : hoy;
        descuento.UsuarioModificacionId = request.UsuarioId;
        descuento.FechaModificacion = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return descuento.ToDto();
    }
}

public class ListarDescuentosAutomaticosHandler : IRequestHandler<ListarDescuentosAutomaticosQuery, IReadOnlyList<DescuentoAutomaticoDto>>
{
    private readonly SigecDbContext _db;
    public ListarDescuentosAutomaticosHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<DescuentoAutomaticoDto>> Handle(ListarDescuentosAutomaticosQuery request, CancellationToken cancellationToken)
    {
        var descuentos = await _db.DescuentosAutomaticos
            .AsNoTracking()
            .Where(d => d.PrestamoId == request.PrestamoId)
            .OrderByDescending(d => d.FechaCreacion)
            .ToListAsync(cancellationToken);

        return descuentos.Select(d => d.ToDto()).ToList();
    }
}
