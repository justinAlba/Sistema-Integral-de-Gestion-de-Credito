using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Clientes;

public class CrearClienteRequest
{
    /// <summary>Física o jurídica — decide qué del resto del bloque de identidad aplica y con
    /// qué documento se registra. Ver TipoPersona.</summary>
    [Required]
    public TipoPersona TipoPersona { get; set; } = TipoPersona.Fisica;

    [Required]
    public TipoDocumentoIdentidad TipoDocumento { get; set; }
    [Required, MaxLength(20)]
    public string NumeroDocumento { get; set; } = string.Empty;
    /// <summary>Nombres (física) o razón social (jurídica).</summary>
    [Required, MaxLength(150)]
    public string Nombres { get; set; } = string.Empty;
    /// <summary>Sólo aplica a persona física — una empresa no tiene apellidos.</summary>
    [MaxLength(150)]
    public string? Apellidos { get; set; }
    /// <summary>Requerido si TipoPersona es Física; no aplica a Jurídica.</summary>
    public DateOnly? FechaNacimiento { get; set; }
    /// <summary>Requerido si TipoPersona es Física; no aplica a Jurídica.</summary>
    public Sexo? Sexo { get; set; }
    [Required, MaxLength(80)]
    public string Nacionalidad { get; set; } = "Dominicana";
    /// <summary>Requerido si TipoPersona es Física; no aplica a Jurídica.</summary>
    public EstadoCivil? EstadoCivil { get; set; }

    [Required, MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;
    [MaxLength(20)]
    public string? TelefonoAlterno { get; set; }
    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    [Required]
    public int SectorId { get; set; }
    [Required, MaxLength(250)]
    public string Direccion { get; set; } = string.Empty;

    // Cumplimiento KYC/AML. EnListaSospechosos no está aquí a propósito — se fija desde una
    // acción dedicada que audite quién y cuándo, no desde el alta/edición general.
    //
    // Todos nullable a propósito, igual razón que Estado más abajo: el frontend actual todavía
    // no tiene UI para estos campos, así que un PUT de edición normal los omite del JSON. Con
    // tipos no-nullable, "omitido" se bindea al default (false/0) y ActualizarClienteHandler los
    // pisaría en cada edición — null = "no lo toques", visto explícitamente = lo actualiza.
    [MaxLength(15)]
    public string? Rnc { get; set; }
    public bool? EsPep { get; set; }
    public TipoPep? TipoPep { get; set; }
    public bool? AdministraFondosPublicos { get; set; }
    public DateOnly? FechaInicioExposicionPep { get; set; }
    public DateOnly? FechaFinExposicionPep { get; set; }
    public bool? EsGubernamental { get; set; }
    public int? CategoriaRiesgoId { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? LimiteCredito { get; set; }

    /// <summary>Sólo se envía si EstadoCivil es Casado o UnionLibre.</summary>
    public ConyugeRequest? Conyuge { get; set; }

    /// <summary>Opcional en el alta — sin ella el socio queda registrado pero no evaluable.</summary>
    public ActividadEconomicaRequest? ActividadEconomica { get; set; }
    public List<EmpresaParticipacionRequest> EmpresasParticipacion { get; set; } = new();
}

/// <summary>
/// Igual que <see cref="CrearClienteRequest"/> más el Estado administrativo,
/// que solo puede cambiarse a través de una actualización.
/// </summary>
public class ActualizarClienteRequest : CrearClienteRequest
{
    /// <summary>
    /// Nullable a propósito: <c>[Required]</c> no detecta un enum omitido (el valor por
    /// defecto de C#, 0, no es "ausente" para la validación de modelo — es un valor válido
    /// como cualquier otro). Sin esto, un cliente que actualiza su perfil sin tocar el
    /// campo Estado lo reseteaba a 0, un valor fuera del CHECK de la base. Si no viene,
    /// se conserva el estado actual.
    /// </summary>
    public EstadoCliente? Estado { get; set; }

    public DateOnly? FechaRetiro { get; set; }
}

/// <summary>
/// Marca/desmarca AML de un cliente. Endpoint dedicado, no parte del alta/edición general —
/// captura quién y cuándo vía HistorialCambio, igual que SobrescrituraEvaluacion hace con sus
/// propias sobrescrituras. Requiere el permiso <c>Cliente.MarcarSospechoso</c>.
/// </summary>
public class MarcarSospechosoRequest
{
    [Required]
    public bool EnListaSospechosos { get; set; }

    [MaxLength(500)]
    public string? Nota { get; set; }
}
