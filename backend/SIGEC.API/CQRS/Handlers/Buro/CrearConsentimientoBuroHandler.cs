using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Buro;
using SIGEC.API.CQRS.Commands.Buro;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Buro;

public class CrearConsentimientoBuroHandler : IRequestHandler<CrearConsentimientoBuroCommand, ConsentimientoBuroDto>
{
    private readonly SigecDbContext _db;

    public CrearConsentimientoBuroHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ConsentimientoBuroDto> Handle(CrearConsentimientoBuroCommand request, CancellationToken cancellationToken)
    {
        var datos = request.Datos;

        var clienteExiste = await _db.Clientes.AnyAsync(c => c.Id == datos.ClienteId, cancellationToken);
        if (!clienteExiste)
        {
            throw new EntidadNoEncontradaException(nameof(Cliente), datos.ClienteId);
        }

        var solicitudExiste = await _db.Solicitudes.AnyAsync(s => s.Id == datos.SolicitudId, cancellationToken);
        if (!solicitudExiste)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), datos.SolicitudId);
        }

        var consentimiento = new ConsentimientoBuro
        {
            ClienteId = datos.ClienteId,
            SolicitudId = datos.SolicitudId,
            Medio = datos.Medio,
            Alcance = datos.Alcance,
            FechaOtorgamiento = DateTime.UtcNow,
            FechaVencimiento = datos.FechaVencimiento,
            DocumentoId = datos.DocumentoId,
            Revocado = false,
        };

        _db.ConsentimientosBuro.Add(consentimiento);
        await _db.SaveChangesAsync(cancellationToken);

        return consentimiento.ToDto();
    }
}
