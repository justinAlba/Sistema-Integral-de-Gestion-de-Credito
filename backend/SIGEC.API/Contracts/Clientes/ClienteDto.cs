using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Clientes;

/// <summary>Expediente completo del cliente (detalle).</summary>
public class ClienteDto
{
    public Guid Id { get; set; }

    public TipoPersona TipoPersona { get; set; }
    public TipoDocumentoIdentidad TipoDocumento { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly? FechaNacimiento { get; set; }
    public Sexo? Sexo { get; set; }
    public string Nacionalidad { get; set; } = string.Empty;
    public EstadoCivil? EstadoCivil { get; set; }

    public string Telefono { get; set; } = string.Empty;
    public string? TelefonoAlterno { get; set; }
    public string? Email { get; set; }

    public int SectorId { get; set; }
    public string Direccion { get; set; } = string.Empty;

    public EstadoCliente Estado { get; set; }
    public DateTime FechaRegistro { get; set; }
    public DateOnly? FechaRetiro { get; set; }

    public string? Rnc { get; set; }

    public bool EsPep { get; set; }
    public TipoPep? TipoPep { get; set; }
    public bool AdministraFondosPublicos { get; set; }
    public DateOnly? FechaInicioExposicionPep { get; set; }
    public DateOnly? FechaFinExposicionPep { get; set; }

    public bool EsGubernamental { get; set; }
    public int? CategoriaRiesgoId { get; set; }
    public decimal? LimiteCredito { get; set; }

    /// <summary>Sólo lectura aquí — se fija desde una acción dedicada de cumplimiento, no desde el alta/edición general del expediente.</summary>
    public bool EnListaSospechosos { get; set; }

    public ConyugeDto? Conyuge { get; set; }
    public ActividadEconomicaDto? ActividadEconomica { get; set; }
    public List<EmpresaParticipacionDto> EmpresasParticipacion { get; set; } = new();
}

/// <summary>Fila liviana para el listado de clientes.</summary>
public class ClienteListItemDto
{
    public Guid Id { get; set; }
    public TipoPersona TipoPersona { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public int SectorId { get; set; }
    public EstadoCliente Estado { get; set; }
    public DateTime FechaRegistro { get; set; }
}
