using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.ConsultasExternas;
using SIGEC.API.CQRS.Commands.ConsultasExternas;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Interfaces;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.ConsultasExternas;

/// <summary>
/// Consulta de buró standalone por cédula (módulo de Consultas Externas). Reutiliza
/// <see cref="IProveedorBuro"/> — el mismo puerto simulado de Fase 4, listo para DataCrédito
/// real el día que exista — pero sin exigir Solicitud ni ConsentimientoBuro: sirve para que
/// un analista busque a alguien antes de que exista expediente. Deduplica por
/// <see cref="ConsultaExternaBuro.NumeroCedula"/> dentro de <c>PoliticaCredito.VigenciaBuroDias</c>
/// (30 por defecto), igual criterio de vigencia que el buró atado a solicitud.
/// </summary>
public class ConsultarBuroExternoHandler : IRequestHandler<ConsultarBuroExternoCommand, ConsultaExternaBuroDto>
{
    private readonly SigecDbContext _db;
    private readonly IProveedorBuro _proveedorBuro;

    public ConsultarBuroExternoHandler(SigecDbContext db, IProveedorBuro proveedorBuro)
    {
        _db = db;
        _proveedorBuro = proveedorBuro;
    }

    public async Task<ConsultaExternaBuroDto> Handle(ConsultarBuroExternoCommand request, CancellationToken cancellationToken)
    {
        var numeroCedula = request.Datos.NumeroCedula;
        if (!ValidadorCedulaDominicana.EsValida(numeroCedula))
        {
            throw new CedulaInvalidaException(numeroCedula);
        }

        var politicaVigente = await _db.PoliticasCredito
            .Where(p => p.EsVigente)
            .FirstOrDefaultAsync(cancellationToken);
        var vigenciaDias = politicaVigente?.VigenciaBuroDias ?? 30;
        var limiteVigencia = DateTime.UtcNow.AddDays(-vigenciaDias);

        var nombresAcreedores = await _db.Acreedores.ToDictionaryAsync(a => a.Id, a => a.Nombre, cancellationToken);

        var consultaVigente = await _db.ConsultasExternasBuro
            .Where(c => c.NumeroCedula == numeroCedula && c.FechaConsulta >= limiteVigencia)
            .OrderByDescending(c => c.FechaConsulta)
            .FirstOrDefaultAsync(cancellationToken);

        if (consultaVigente is not null)
        {
            return consultaVigente.ToDto(reutilizada: true, nombresAcreedores);
        }

        var cliente = await _db.Clientes
            .FirstOrDefaultAsync(c => c.NumeroDocumento == numeroCedula, cancellationToken);

        // Sin expediente todavía: se deriva un Guid determinista de la cédula para que
        // BuroSimulado (que siembra su Random por ClienteId) devuelva siempre el mismo
        // reporte para la misma cédula, aunque nunca se haya abierto un Cliente.
        var clienteIdParaSimular = cliente?.Id ?? GuidDesdeTexto(numeroCedula);

        var acreedoresIds = await _db.Acreedores.Where(a => a.Activo).Select(a => a.Id).ToListAsync(cancellationToken);
        var monedasIds = await _db.Monedas.Where(m => m.Activo).Select(m => m.Id).ToListAsync(cancellationToken);

        var reporte = await _proveedorBuro.ConsultarAsync(clienteIdParaSimular, acreedoresIds, monedasIds, cancellationToken);

        var nuevaConsulta = new ConsultaExternaBuro
        {
            NumeroCedula = numeroCedula,
            ClienteId = cliente?.Id,
            Proveedor = "SIMULADO",
            Score = reporte.Score,
            CantidadCuentas = reporte.Cuentas.Count,
            RespuestaCruda = JsonSerializer.Serialize(reporte),
            FechaConsulta = DateTime.UtcNow,
            UsuarioConsultaId = request.UsuarioId,
        };

        _db.ConsultasExternasBuro.Add(nuevaConsulta);
        await _db.SaveChangesAsync(cancellationToken);

        return nuevaConsulta.ToDto(reutilizada: false, nombresAcreedores);
    }

    private static Guid GuidDesdeTexto(string texto)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(texto));
        return new Guid(hash);
    }
}
