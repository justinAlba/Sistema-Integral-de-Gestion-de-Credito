using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.RazonesRechazo;
using SIGEC.API.CQRS.Commands.RazonesRechazo;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.API.CQRS.Queries.RazonesRechazo;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.RazonesRechazo;

public class ObtenerRazonesRechazoHandler : IRequestHandler<ObtenerRazonesRechazoQuery, IReadOnlyList<RazonRechazoDto>>
{
    private readonly SigecDbContext _db;
    public ObtenerRazonesRechazoHandler(SigecDbContext db) => _db = db;

    public async Task<IReadOnlyList<RazonRechazoDto>> Handle(ObtenerRazonesRechazoQuery request, CancellationToken ct) =>
        await _db.RazonesRechazo.AsNoTracking().OrderBy(r => r.Nombre)
            .Select(r => r.ToDto()).ToListAsync(ct);
}

/// <summary>Alta de una razón de rechazo. Exige el mismo permiso que decidir sobre una solicitud —
/// quien puede rechazar es quien administra el catálogo de por qué se rechaza.</summary>
public class CrearRazonRechazoHandler : IRequestHandler<CrearRazonRechazoCommand, RazonRechazoDto>
{
    private const string PermisoRequerido = "Evaluacion.Decidir";
    private readonly SigecDbContext _db;
    public CrearRazonRechazoHandler(SigecDbContext db) => _db = db;

    public async Task<RazonRechazoDto> Handle(CrearRazonRechazoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var nombre = request.Datos.Nombre.Trim();
        var yaExiste = await _db.RazonesRechazo.AnyAsync(r => r.Nombre == nombre, ct);
        if (yaExiste)
        {
            throw new RazonRechazoDuplicadaException(nombre);
        }

        var razon = new RazonRechazo { Nombre = nombre };
        _db.RazonesRechazo.Add(razon);
        await _db.SaveChangesAsync(ct);

        return razon.ToDto();
    }
}

/// <summary>Elimina una razón de rechazo. Falla si alguna solicitud ya la referencia — el FK
/// (DeleteBehavior.Restrict) lo impediría igual, pero se valida antes para un error de dominio claro.</summary>
public class EliminarRazonRechazoHandler : IRequestHandler<EliminarRazonRechazoCommand>
{
    private const string PermisoRequerido = "Evaluacion.Decidir";
    private readonly SigecDbContext _db;
    public EliminarRazonRechazoHandler(SigecDbContext db) => _db = db;

    public async Task Handle(EliminarRazonRechazoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var razon = await _db.RazonesRechazo.FirstOrDefaultAsync(r => r.Id == request.Id, ct);
        if (razon is null)
        {
            throw new EntidadNoEncontradaException(nameof(RazonRechazo), request.Id);
        }

        var enUso = await _db.Solicitudes.AnyAsync(s => s.RazonRechazoId == request.Id, ct);
        if (enUso)
        {
            throw new RazonRechazoEnUsoException(request.Id);
        }

        _db.RazonesRechazo.Remove(razon);
        await _db.SaveChangesAsync(ct);
    }
}

/// <summary>Activa/inactiva una razón — la alternativa a eliminar cuando ya está en uso, o
/// simplemente para retirarla del catálogo activo sin perder el historial.</summary>
public class CambiarEstadoRazonRechazoHandler : IRequestHandler<CambiarEstadoRazonRechazoCommand, RazonRechazoDto>
{
    private const string PermisoRequerido = "Evaluacion.Decidir";
    private readonly SigecDbContext _db;
    public CambiarEstadoRazonRechazoHandler(SigecDbContext db) => _db = db;

    public async Task<RazonRechazoDto> Handle(CambiarEstadoRazonRechazoCommand request, CancellationToken ct)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, ct);

        var razon = await _db.RazonesRechazo.FirstOrDefaultAsync(r => r.Id == request.Id, ct);
        if (razon is null)
        {
            throw new EntidadNoEncontradaException(nameof(RazonRechazo), request.Id);
        }

        razon.Activo = request.Activo;
        await _db.SaveChangesAsync(ct);

        return razon.ToDto();
    }
}
