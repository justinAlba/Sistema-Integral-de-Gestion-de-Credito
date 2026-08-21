using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Pagos;
using SIGEC.API.CQRS.Commands.Pagos;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Pagos;

/// <summary>
/// Etapa 9 del flujo — vida del préstamo. Antes de aplicar el pago, envejece la mora de todas
/// las cuotas vencidas y no pagadas (para que <c>DiasMoraActual</c> refleje el día de hoy, no el
/// último pago). Luego aplica el monto FIFO: la cuota más antigua sin saldar primero. No
/// prorratea capital/interés en pagos parciales — el capital de una cuota sólo se descuenta del
/// saldo del préstamo cuando esa cuota queda completamente saldada; es una simplificación
/// documentada, no un cálculo de interés compuesto sobre saldos parciales.
/// </summary>
public class RegistrarPagoHandler : IRequestHandler<RegistrarPagoCommand, PagoDto>
{
    private readonly SigecDbContext _db;

    public RegistrarPagoHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PagoDto> Handle(RegistrarPagoCommand request, CancellationToken cancellationToken)
    {
        if (request.Datos.Monto <= 0)
        {
            throw new MontoPagoInvalidoException();
        }

        var prestamo = await _db.Set<Prestamo>()
            .Include(p => p.CondicionCredito)
            .Include(p => p.Cuotas)
            .FirstOrDefaultAsync(p => p.Id == request.PrestamoId, cancellationToken);
        if (prestamo is null)
        {
            throw new EntidadNoEncontradaException(nameof(Prestamo), request.PrestamoId);
        }

        if (prestamo.Estado is not (EstadoPrestamo.Vigente or EstadoPrestamo.Atrasado))
        {
            throw new PrestamoNoPagableException(prestamo.Id, prestamo.Estado.ToString());
        }

        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        EnvejecerMora(prestamo, hoy);

        var pago = new Pago
        {
            PrestamoId = prestamo.Id,
            Fecha = DateTime.UtcNow,
            Monto = request.Datos.Monto,
            MetodoPago = request.Datos.MetodoPago,
            Referencia = request.Datos.Referencia,
            UsuarioRegistroId = request.UsuarioId,
        };

        var montoDisponible = request.Datos.Monto;
        foreach (var cuota in prestamo.Cuotas.Where(c => c.Estado != EstadoCuota.Pagada).OrderBy(c => c.Numero))
        {
            if (montoDisponible <= 0)
            {
                break;
            }

            // Saldo pendiente de la cuota incluye la mora acumulada — se cobra antes que capital nuevo.
            var saldoCuota = cuota.CuotaTotal + cuota.Mora - cuota.MontoPagado;
            var aplicado = Math.Min(montoDisponible, saldoCuota);
            if (aplicado <= 0)
            {
                continue;
            }

            cuota.MontoPagado += aplicado;
            montoDisponible -= aplicado;

            pago.PagosCuotas.Add(new PagoCuota { CuotaId = cuota.Id, MontoAplicado = aplicado });

            var saldoRestante = cuota.CuotaTotal + cuota.Mora - cuota.MontoPagado;
            if (saldoRestante <= 0.01m)
            {
                cuota.Estado = EstadoCuota.Pagada;
                cuota.SaldoPendiente = 0;
                cuota.FechaPago = DateTime.UtcNow;
                prestamo.SaldoCapital -= cuota.Capital;
            }
            else
            {
                cuota.Estado = cuota.FechaVencimiento < hoy ? EstadoCuota.Atrasada : EstadoCuota.Parcial;
                cuota.SaldoPendiente = saldoRestante;
            }
        }

        _db.Set<Pago>().Add(pago);

        RecalcularEstadoPrestamo(prestamo, hoy);

        if (prestamo.Cuotas.All(c => c.Estado == EstadoCuota.Pagada))
        {
            prestamo.Estado = EstadoPrestamo.Cancelado;
        }

        await _db.SaveChangesAsync(cancellationToken);

        return new PagoDto(pago.Id, pago.PrestamoId, pago.Fecha, pago.Monto, pago.MetodoPago.ToString(), pago.Referencia, montoDisponible);
    }

    /// <summary>
    /// Recalcula la mora de toda cuota vencida y no saldada, con la tasa moratoria anual de la
    /// condición del préstamo, prorrateada a diario sobre 360 días (convención financiera
    /// estándar para intereses de mora, no calendario real).
    /// </summary>
    private static void EnvejecerMora(Prestamo prestamo, DateOnly hoy)
    {
        var tasaDiaria = prestamo.CondicionCredito.TasaMoratoria / 100 / 360;

        foreach (var cuota in prestamo.Cuotas.Where(c => c.Estado != EstadoCuota.Pagada))
        {
            if (cuota.FechaVencimiento >= hoy)
            {
                continue;
            }

            var diasAtraso = hoy.DayNumber - cuota.FechaVencimiento.DayNumber;
            var saldoCapitalEIntereses = cuota.CuotaTotal - cuota.MontoPagado;
            cuota.Mora = Math.Round(saldoCapitalEIntereses * tasaDiaria * diasAtraso, 2);
            cuota.Estado = EstadoCuota.Atrasada;
        }
    }

    private static void RecalcularEstadoPrestamo(Prestamo prestamo, DateOnly hoy)
    {
        var cuotaMasAtrasada = prestamo.Cuotas
            .Where(c => c.Estado == EstadoCuota.Atrasada)
            .OrderBy(c => c.FechaVencimiento)
            .FirstOrDefault();

        prestamo.DiasMoraActual = cuotaMasAtrasada is null ? 0 : hoy.DayNumber - cuotaMasAtrasada.FechaVencimiento.DayNumber;
        if (prestamo.Estado != EstadoPrestamo.Cancelado)
        {
            prestamo.Estado = prestamo.DiasMoraActual > 0 ? EstadoPrestamo.Atrasado : EstadoPrestamo.Vigente;
        }
    }
}
