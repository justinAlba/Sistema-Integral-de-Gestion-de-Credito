using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Clientes;
using SIGEC.API.CQRS.Commands.Clientes;
using SIGEC.API.CQRS.Handlers.Identidad;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Clientes;

public class CrearClienteHandler : IRequestHandler<CrearClienteCommand, ClienteDto>
{
    private readonly SigecDbContext _db;
    private readonly ValidacionCedulaService _validacionCedula;

    public CrearClienteHandler(SigecDbContext db, ValidacionCedulaService validacionCedula)
    {
        _db = db;
        _validacionCedula = validacionCedula;
    }

    public async Task<ClienteDto> Handle(CrearClienteCommand request, CancellationToken cancellationToken)
    {
        var datos = request.Datos;

        var yaExiste = await _db.Clientes
            .AnyAsync(c => c.NumeroDocumento == datos.NumeroDocumento, cancellationToken);
        if (yaExiste)
        {
            throw new DocumentoDuplicadoException(datos.NumeroDocumento);
        }

        ValidadorTipoPersona.Validar(datos.TipoPersona, datos.TipoDocumento, datos.FechaNacimiento, datos.Sexo, datos.EstadoCivil);

        // Fase 10: se dispara al registrar un socio nuevo, bloquea en el alta si el dígito
        // verificador no cuadra. Sólo aplica a cédula — un pasaporte o un RNC no tienen este formato.
        if (datos.TipoDocumento == TipoDocumentoIdentidad.Cedula)
        {
            await _validacionCedula.ValidarYRegistrarAsync(datos.NumeroDocumento, clienteId: null, cancellationToken);
        }

        var situacionLaboralId = await ResolutorSituacionLaboral.ResolverIdAsync(_db, datos.ActividadEconomica, cancellationToken);

        var cliente = new Cliente
        {
            TipoPersona = datos.TipoPersona,
            TipoDocumento = datos.TipoDocumento,
            NumeroDocumento = datos.NumeroDocumento,
            Nombres = datos.Nombres,
            Apellidos = datos.Apellidos ?? string.Empty,
            FechaNacimiento = datos.FechaNacimiento,
            Sexo = datos.Sexo,
            Nacionalidad = datos.Nacionalidad,
            EstadoCivil = datos.EstadoCivil,
            Telefono = datos.Telefono,
            TelefonoAlterno = datos.TelefonoAlterno,
            Email = datos.Email,
            SectorId = datos.SectorId,
            Direccion = datos.Direccion,
            Estado = Domain.Enums.EstadoCliente.Activo,
            FechaRegistro = DateTime.UtcNow,
            Rnc = datos.Rnc,
            EsPep = datos.EsPep ?? false,
            TipoPep = datos.TipoPep,
            AdministraFondosPublicos = datos.AdministraFondosPublicos ?? false,
            FechaInicioExposicionPep = datos.FechaInicioExposicionPep,
            FechaFinExposicionPep = datos.FechaFinExposicionPep,
            EsGubernamental = datos.EsGubernamental ?? false,
            CategoriaRiesgoId = datos.CategoriaRiesgoId,
            LimiteCredito = datos.LimiteCredito,
            Conyuge = datos.Conyuge?.ToEntity(),
            // Opcional en el alta: sin actividad económica el socio queda registrado pero
            // no evaluable (§Etapa 0 del flujo) hasta que se complete el expediente.
            // Insertarla con SituacionLaboralId=0 por defecto viola la FK a SituacionesLaborales.
            ActividadEconomica = datos.ActividadEconomica?.ToEntity(situacionLaboralId!.Value),
            EmpresasParticipacion = datos.EmpresasParticipacion.Select(e => e.ToEntity()).ToList(),
        };

        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync(cancellationToken);

        return cliente.ToDto();
    }
}
