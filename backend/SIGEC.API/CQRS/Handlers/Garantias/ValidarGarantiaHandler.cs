using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Garantias;
using SIGEC.API.CQRS.Commands.Garantias;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Garantias;

/// <summary>
/// Las cuatro compuertas de la etapa 8 (docs/FLUJO-Solicitud-Credito.md): existe, tasación
/// vigente, cubre el monto (según <c>GrupoGarantia.CoberturaMinima</c>) y documentación
/// completa. <c>Aprobada</c> es la conjunción de las cuatro — ninguna se puede saltar a mano.
/// </summary>
public class ValidarGarantiaHandler : IRequestHandler<ValidarGarantiaCommand, ValidacionGarantiaDto>
{
    private readonly SigecDbContext _db;

    public ValidarGarantiaHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ValidacionGarantiaDto> Handle(ValidarGarantiaCommand request, CancellationToken cancellationToken)
    {
        var garantia = await _db.Set<Garantia>()
            .Include(g => g.GrupoGarantia)
            .FirstOrDefaultAsync(g => g.Id == request.GarantiaId && g.SolicitudId == request.SolicitudId, cancellationToken);
        if (garantia is null)
        {
            throw new EntidadNoEncontradaException(nameof(Garantia), request.GarantiaId);
        }

        // El monto a cubrir es el aprobado si ya hay una decisión sobre una propuesta (Fase 8);
        // si aún no la hay, se valida contra lo solicitado — la garantía no debería esperar a
        // que el analista termine de negociar condiciones para saber si alcanza.
        var condicionAprobada = await _db.Set<PropuestaCredito>()
            .Where(p => p.SolicitudId == request.SolicitudId && p.CondicionAprobadaId != null)
            .OrderByDescending(p => p.FechaPropuesta)
            .Select(p => p.CondicionAprobada!)
            .FirstOrDefaultAsync(cancellationToken);

        var condicionAValidar = condicionAprobada ?? await _db.Set<CondicionCredito>()
            .Where(c => c.SolicitudId == request.SolicitudId && c.Tipo == Domain.Enums.TipoCondicionCredito.Solicitada)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new EntidadNoEncontradaException("CondicionCredito", request.SolicitudId);

        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var existe = true; // Se validó al hacer el lookup: si no existiera, ya se lanzó la excepción.
        var tasacionVigente = garantia.FechaVencimientoTasacion is null || garantia.FechaVencimientoTasacion >= hoy;
        var cubreMonto = garantia.ValorTasado >= condicionAValidar.Monto * garantia.GrupoGarantia.CoberturaMinima;
        var documentacionCompleta = request.Datos.DocumentacionCompleta;
        var aprobada = existe && tasacionVigente && cubreMonto && documentacionCompleta;

        var validacion = new ValidacionGarantia
        {
            SolicitudId = request.SolicitudId,
            GarantiaId = garantia.Id,
            Existe = existe,
            TasacionVigente = tasacionVigente,
            CubreMonto = cubreMonto,
            DocumentacionCompleta = documentacionCompleta,
            Aprobada = aprobada,
            Observaciones = request.Datos.Observaciones,
            UsuarioValidacionId = request.UsuarioId,
            FechaValidacion = DateTime.UtcNow,
        };

        _db.Set<ValidacionGarantia>().Add(validacion);
        await _db.SaveChangesAsync(cancellationToken);

        return new ValidacionGarantiaDto(
            validacion.Id, validacion.GarantiaId, validacion.Existe, validacion.TasacionVigente, validacion.CubreMonto,
            validacion.DocumentacionCompleta, validacion.Aprobada, validacion.Observaciones, validacion.FechaValidacion);
    }
}
