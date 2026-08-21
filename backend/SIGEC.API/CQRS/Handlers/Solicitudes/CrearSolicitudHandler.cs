using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Commands.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

public class CrearSolicitudHandler : IRequestHandler<CrearSolicitudCommand, SolicitudDto>
{
    private readonly SigecDbContext _db;

    public CrearSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<SolicitudDto> Handle(CrearSolicitudCommand request, CancellationToken cancellationToken)
    {
        var datos = request.Datos;

        var clienteExiste = await _db.Clientes.AnyAsync(c => c.Id == datos.ClienteId, cancellationToken);
        if (!clienteExiste)
        {
            throw new EntidadNoEncontradaException(nameof(Cliente), datos.ClienteId);
        }

        var tieneActividadEconomica = await _db.ActividadesEconomicas
            .AnyAsync(a => a.ClienteId == datos.ClienteId, cancellationToken);
        if (!tieneActividadEconomica)
        {
            throw new ActividadEconomicaFaltanteException(datos.ClienteId);
        }

        // Validado contra Advansys (PR_SOCO/PR_SOCY: 45,445 co-solicitantes + 90,890 cónyuges
        // reales con su propio patrimonio) — un relacionado que computa ingreso necesita su
        // propia ActividadEconomica, igual que el titular. No se duplica el modelo: se reusa
        // Cliente→ActividadEconomica, ya que todo relacionado es un Cliente real.
        await ValidacionesSolicitud.ExigirActividadEconomicaDeRelacionadosAsync(_db, datos.Relacionados, cancellationToken);

        var titulares = datos.Relacionados.Where(r => r.EsTitular).ToList();
        if (titulares.Count > 1)
        {
            throw new TitularInconsistenteException(
                "Una solicitud no puede tener más de un cosolicitante marcado como titular.");
        }
        if (titulares.Count == 1 && titulares[0].ClienteId != datos.ClienteId)
        {
            throw new TitularInconsistenteException(
                "El cosolicitante marcado como titular (EsTitular=true) debe ser el mismo cliente de la solicitud.");
        }

        var numeroSolicitud = await GenerarNumeroSolicitudAsync(cancellationToken);

        var estaCompleta = datos.Condiciones is not null && titulares.Count == 1;

        var solicitud = new Solicitud
        {
            NumeroSolicitud = numeroSolicitud,
            ClienteId = datos.ClienteId,
            TipoProductoId = datos.TipoProductoId,
            DestinoCreditoId = datos.DestinoCreditoId,
            ClasificacionPrestamoId = datos.ClasificacionPrestamoId,
            Estado = estaCompleta ? EstadoSolicitud.Creada : EstadoSolicitud.Temporal,
            NotasAdicionales = datos.NotasAdicionales,
        };

        if (datos.Condiciones is not null)
        {
            solicitud.CondicionesCredito.Add(datos.Condiciones.ToEntity(TipoCondicionCredito.Solicitada));
        }

        foreach (var relacionado in datos.Relacionados)
        {
            solicitud.Relacionados.Add(relacionado.ToEntity());
        }

        foreach (var garantia in datos.Garantias)
        {
            solicitud.Garantias.Add(garantia.ToEntity());
        }

        _db.Solicitudes.Add(solicitud);
        await _db.SaveChangesAsync(cancellationToken);

        return await CargarDtoAsync(solicitud.Id, cancellationToken);
    }

    private async Task<string> GenerarNumeroSolicitudAsync(CancellationToken cancellationToken)
    {
        var anio = DateTime.UtcNow.Year;
        var prefijo = $"SOL-{anio}-";

        var ultimoNumero = await _db.Solicitudes
            .Where(s => s.NumeroSolicitud.StartsWith(prefijo))
            .Select(s => s.NumeroSolicitud)
            .OrderByDescending(n => n)
            .FirstOrDefaultAsync(cancellationToken);

        var siguienteCorrelativo = 1;
        if (ultimoNumero is not null && int.TryParse(ultimoNumero.AsSpan(prefijo.Length), out var ultimoCorrelativo))
        {
            siguienteCorrelativo = ultimoCorrelativo + 1;
        }

        return $"{prefijo}{siguienteCorrelativo:D5}";
    }

    private async Task<SolicitudDto> CargarDtoAsync(Guid id, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .AsNoTracking()
            .Include(s => s.Cliente)
            .Include(s => s.CondicionesCredito)
            .Include(s => s.Relacionados).ThenInclude(r => r.Cliente)
            .Include(s => s.Garantias).ThenInclude(g => g.Garante)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosVehiculo)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosInmueble!).ThenInclude(i => i.Provincia)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosInmueble!).ThenInclude(i => i.Municipio)
            .FirstAsync(s => s.Id == id, cancellationToken);

        return solicitud.ToDto();
    }
}
