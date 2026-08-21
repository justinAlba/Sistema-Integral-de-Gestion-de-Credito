using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Politicas;
using SIGEC.API.CQRS.Commands.Politicas;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Politicas;

/// <summary>
/// Crea una nueva versión de la política y archiva la vigente — nunca la muta. Exige el permiso
/// <c>Politica.Configurar</c> y una justificación no vacía del cambio (mismo criterio que rige
/// toda decisión manual sobre el motor, ver <see cref="JustificacionRequeridaException"/>).
/// </summary>
public class CrearVersionPoliticaCreditoHandler : IRequestHandler<CrearVersionPoliticaCreditoCommand, PoliticaCreditoDto>
{
    private readonly SigecDbContext _db;

    public CrearVersionPoliticaCreditoHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PoliticaCreditoDto> Handle(CrearVersionPoliticaCreditoCommand request, CancellationToken cancellationToken)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, "Politica.Configurar", cancellationToken);

        var datos = request.Datos;
        if (string.IsNullOrWhiteSpace(datos.Motivo))
        {
            throw new JustificacionRequeridaException("Cambiar la política de crédito");
        }
        ValidarRangos(datos);

        var vigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");

        var ultimoNumero = await _db.PoliticasCredito.MaxAsync(p => (int?)p.NumeroVersion, cancellationToken) ?? 0;
        var ahora = DateTime.UtcNow;

        vigente.EsVigente = false;
        vigente.FechaVigenciaHasta = ahora;
        vigente.FechaModificacion = ahora;
        vigente.UsuarioModificacionId = request.UsuarioId;

        var nueva = new PoliticaCredito
        {
            Id = Guid.NewGuid(),
            NumeroVersion = ultimoNumero + 1,
            EsVigente = true,
            UmbralAprobacion = datos.UmbralAprobacion,
            MinimoBaseEvaluable = datos.MinimoBaseEvaluable,
            PorcentajeMaxEndeudamiento = datos.PorcentajeMaxEndeudamiento,
            PorcentajeMaxComprometible = datos.PorcentajeMaxComprometible,
            FactorDestinoMaximo = datos.FactorDestinoMaximo,
            FactorDestinoMinimo = datos.FactorDestinoMinimo,
            FactorCapacidadBase = datos.FactorCapacidadBase,
            AjusteFactorAprecioGarantia = datos.AjusteFactorAprecioGarantia,
            AjusteFactorProductivo = datos.AjusteFactorProductivo,
            AjusteFactorGastosRecurrentes = datos.AjusteFactorGastosRecurrentes,
            AjusteFactorConsume = datos.AjusteFactorConsume,
            AjusteFactorDiscrecional = datos.AjusteFactorDiscrecional,
            VigenciaBuroDias = datos.VigenciaBuroDias,
            MotivoCambio = datos.Motivo,
            FechaVigenciaDesde = ahora,
            FechaCreacion = ahora,
            UsuarioCreacionId = request.UsuarioId,
        };

        _db.PoliticasCredito.Add(nueva);
        await _db.SaveChangesAsync(cancellationToken);

        return PoliticaCreditoMapper.MapearDto(nueva);
    }

    private static void ValidarRangos(CrearVersionPoliticaCreditoRequest d)
    {
        if (d.UmbralAprobacion is < 0 or > 100)
        {
            throw new PoliticaCreditoInvalidaException("El umbral de aprobación debe estar entre 0 y 100.");
        }
        if (d.PorcentajeMaxEndeudamiento is < 0 or > 100)
        {
            throw new PoliticaCreditoInvalidaException("El % máximo de endeudamiento debe estar entre 0 y 100.");
        }
        if (d.PorcentajeMaxComprometible is < 0 or > 100)
        {
            throw new PoliticaCreditoInvalidaException("El % máximo comprometible debe estar entre 0 y 100.");
        }
        if (d.MinimoBaseEvaluable < 0)
        {
            throw new PoliticaCreditoInvalidaException("El mínimo de base evaluable no puede ser negativo.");
        }
        if (d.FactorDestinoMaximo < 1)
        {
            throw new PoliticaCreditoInvalidaException("El factor de destino máximo no puede ser menor a 1.0000 (1.0000 desactiva el bono).");
        }
        if (d.FactorDestinoMinimo <= 0 || d.FactorDestinoMinimo > 1)
        {
            throw new PoliticaCreditoInvalidaException("El factor de destino mínimo debe estar entre 0 (exclusivo) y 1.0000.");
        }
        if (d.FactorDestinoMinimo > d.FactorDestinoMaximo)
        {
            throw new PoliticaCreditoInvalidaException("El factor de destino mínimo no puede ser mayor al máximo.");
        }
        if (d.FactorCapacidadBase <= 0)
        {
            throw new PoliticaCreditoInvalidaException("El factor base de capacidad debe ser mayor a 0.");
        }
        if (d.VigenciaBuroDias <= 0)
        {
            throw new PoliticaCreditoInvalidaException("La vigencia del buró en días debe ser mayor a 0.");
        }
    }
}
