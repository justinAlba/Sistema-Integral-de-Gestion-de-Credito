using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Clientes;
using SIGEC.API.CQRS.Commands.Clientes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Clientes;

public class ActualizarClienteHandler : IRequestHandler<ActualizarClienteCommand, ClienteDto>
{
    private readonly SigecDbContext _db;

    public ActualizarClienteHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ClienteDto> Handle(ActualizarClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = await _db.Clientes
            .Include(c => c.Conyuge)
            .Include(c => c.ActividadEconomica)
            .Include(c => c.EmpresasParticipacion)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (cliente is null)
        {
            throw new EntidadNoEncontradaException(nameof(Cliente), request.Id);
        }

        var datos = request.Datos;

        var documentoEnUso = await _db.Clientes.AnyAsync(
            c => c.NumeroDocumento == datos.NumeroDocumento && c.Id != request.Id,
            cancellationToken);
        if (documentoEnUso)
        {
            throw new DocumentoDuplicadoException(datos.NumeroDocumento);
        }

        ValidadorTipoPersona.Validar(datos.TipoPersona, datos.TipoDocumento, datos.FechaNacimiento, datos.Sexo, datos.EstadoCivil);

        cliente.TipoPersona = datos.TipoPersona;
        cliente.TipoDocumento = datos.TipoDocumento;
        cliente.NumeroDocumento = datos.NumeroDocumento;
        cliente.Nombres = datos.Nombres;
        cliente.Apellidos = datos.Apellidos ?? string.Empty;
        cliente.FechaNacimiento = datos.FechaNacimiento;
        cliente.Sexo = datos.Sexo;
        cliente.Nacionalidad = datos.Nacionalidad;
        cliente.EstadoCivil = datos.EstadoCivil;
        cliente.Telefono = datos.Telefono;
        cliente.TelefonoAlterno = datos.TelefonoAlterno;
        cliente.Email = datos.Email;
        cliente.SectorId = datos.SectorId;
        cliente.Direccion = datos.Direccion;
        if (datos.Estado is not null)
        {
            cliente.Estado = datos.Estado.Value;
        }

        // Mismo criterio que Estado arriba: el frontend actual no tiene UI para estos campos
        // todavía, así que los omite del JSON en cada edición normal. Si aquí se pisaran sin
        // condición (como pasaba antes de este fix), cada edición de teléfono/dirección borraba
        // en silencio el RNC, las banderas PEP/AML, la categoría de riesgo y el límite de
        // crédito ya cargados. Sólo se tocan si vinieron explícitos en el request.
        if (datos.FechaRetiro is not null)
        {
            cliente.FechaRetiro = datos.FechaRetiro;
        }
        if (datos.Rnc is not null)
        {
            cliente.Rnc = datos.Rnc;
        }
        if (datos.EsPep is not null)
        {
            cliente.EsPep = datos.EsPep.Value;
        }
        if (datos.TipoPep is not null)
        {
            cliente.TipoPep = datos.TipoPep;
        }
        if (datos.AdministraFondosPublicos is not null)
        {
            cliente.AdministraFondosPublicos = datos.AdministraFondosPublicos.Value;
        }
        if (datos.FechaInicioExposicionPep is not null)
        {
            cliente.FechaInicioExposicionPep = datos.FechaInicioExposicionPep;
        }
        if (datos.FechaFinExposicionPep is not null)
        {
            cliente.FechaFinExposicionPep = datos.FechaFinExposicionPep;
        }
        if (datos.EsGubernamental is not null)
        {
            cliente.EsGubernamental = datos.EsGubernamental.Value;
        }
        if (datos.CategoriaRiesgoId is not null)
        {
            cliente.CategoriaRiesgoId = datos.CategoriaRiesgoId;
        }
        if (datos.LimiteCredito is not null)
        {
            cliente.LimiteCredito = datos.LimiteCredito;
        }

        if (datos.Conyuge is null)
        {
            if (cliente.Conyuge is not null)
            {
                _db.Remove(cliente.Conyuge);
                cliente.Conyuge = null;
            }
        }
        else if (cliente.Conyuge is null)
        {
            cliente.Conyuge = datos.Conyuge.ToEntity();
        }
        else
        {
            cliente.Conyuge.UpdateFrom(datos.Conyuge);
        }

        if (datos.ActividadEconomica is not null)
        {
            var situacionLaboralId = (await ResolutorSituacionLaboral.ResolverIdAsync(_db, datos.ActividadEconomica, cancellationToken))!.Value;
            if (cliente.ActividadEconomica is null)
            {
                cliente.ActividadEconomica = datos.ActividadEconomica.ToEntity(situacionLaboralId);
            }
            else
            {
                cliente.ActividadEconomica.UpdateFrom(datos.ActividadEconomica, situacionLaboralId);
            }
        }

        // Estrategia simple: reemplazar por completo las empresas de participación.
        cliente.EmpresasParticipacion.Clear();
        foreach (var empresa in datos.EmpresasParticipacion)
        {
            cliente.EmpresasParticipacion.Add(empresa.ToEntity());
        }

        await _db.SaveChangesAsync(cancellationToken);

        return cliente.ToDto();
    }
}
