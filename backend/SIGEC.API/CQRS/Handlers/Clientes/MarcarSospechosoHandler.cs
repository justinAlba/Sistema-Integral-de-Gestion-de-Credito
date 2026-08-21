using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Clientes;
using SIGEC.API.CQRS.Commands.Clientes;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Clientes;

/// <summary>
/// Único punto de escritura de <see cref="Cliente.EnListaSospechosos"/> — no es parte del
/// alta/edición general del expediente (Fase 15) porque es una marca AML que exige saber quién y
/// cuándo. Doble candado, mismo patrón que SobrescribirDetalleHandler: permiso de negocio
/// (<c>Cliente.MarcarSospechoso</c>) + justificación obligatoria al marcar (no al desmarcar).
/// </summary>
public class MarcarSospechosoHandler : IRequestHandler<MarcarSospechosoCommand, ClienteDto>
{
    private readonly SigecDbContext _db;
    public MarcarSospechosoHandler(SigecDbContext db) => _db = db;

    public async Task<ClienteDto> Handle(MarcarSospechosoCommand request, CancellationToken cancellationToken)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, "Cliente.MarcarSospechoso", cancellationToken);

        var cliente = await _db.Clientes
            .Include(c => c.Conyuge)
            .Include(c => c.ActividadEconomica)
            .Include(c => c.EmpresasParticipacion)
            .FirstOrDefaultAsync(c => c.Id == request.ClienteId, cancellationToken);
        if (cliente is null)
        {
            throw new EntidadNoEncontradaException(nameof(Cliente), request.ClienteId);
        }

        var datos = request.Datos;
        if (datos.EnListaSospechosos && string.IsNullOrWhiteSpace(datos.Nota))
        {
            throw new JustificacionRequeridaException("Marcar un cliente en lista de sospechosos");
        }

        var valorAnterior = cliente.EnListaSospechosos;
        if (valorAnterior == datos.EnListaSospechosos)
        {
            // Sin cambio real — no genera ruido en el historial.
            return cliente.ToDto();
        }

        _db.Set<HistorialCambio>().Add(new HistorialCambio
        {
            EntidadTipo = nameof(Cliente),
            EntidadId = cliente.Id,
            Campo = nameof(Cliente.EnListaSospechosos),
            ValorAnterior = valorAnterior.ToString(),
            ValorNuevo = datos.EnListaSospechosos.ToString(),
            UsuarioId = request.UsuarioId,
            Motivo = datos.Nota,
        });

        cliente.EnListaSospechosos = datos.EnListaSospechosos;
        cliente.FechaMarcadoSospechoso = DateTime.UtcNow;
        cliente.UsuarioMarcadoSospechosoId = request.UsuarioId;
        cliente.NotaSospechoso = datos.Nota;

        await _db.SaveChangesAsync(cancellationToken);

        return cliente.ToDto();
    }
}
