using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Entidad troncal del expediente KYC. La localización se resuelve por
/// <see cref="SectorId"/> (que a su vez cuelga de Municipio → Provincia); ya
/// no se guarda como texto libre. El cónyuge, la actividad económica y las
/// empresas donde participa viven en entidades relacionadas: <see cref="Conyuge"/>
/// (1:1 opcional), <see cref="ActividadEconomica"/> (1:1) y
/// <see cref="EmpresaParticipacion"/> (1:N).
/// </summary>
public class Cliente
{
    public Guid Id { get; set; }

    // Identidad. TipoPersona decide qué del resto aplica: Física usa Nombres+Apellidos con
    // FechaNacimiento/Sexo/EstadoCivil (documento Cédula o Pasaporte); Jurídica usa sólo Nombres
    // como razón social — los otros tres no tienen sentido para una empresa y quedan null
    // (documento siempre Rnc). Ver TipoPersona y TipoDocumentoIdentidad.
    public TipoPersona TipoPersona { get; set; } = TipoPersona.Fisica;
    public TipoDocumentoIdentidad TipoDocumento { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly? FechaNacimiento { get; set; }
    public Sexo? Sexo { get; set; }
    public string Nacionalidad { get; set; } = "Dominicana";
    public EstadoCivil? EstadoCivil { get; set; }

    // Contacto
    public string Telefono { get; set; } = string.Empty;
    public string? TelefonoAlterno { get; set; }
    public string? Email { get; set; }

    // Localización
    public int SectorId { get; set; }
    public Sector Sector { get; set; } = null!;
    public string Direccion { get; set; } = string.Empty;

    // Estado administrativo
    public EstadoCliente Estado { get; set; } = EstadoCliente.Activo;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public DateOnly? FechaRetiro { get; set; }

    // Identificación fiscal adicional — sólo tiene sentido para TipoPersona.Fisica: una persona
    // física puede tener cédula (identidad) y un RNC propio como comerciante a la vez. Para
    // TipoPersona.Juridica el RNC YA ES el documento de identidad (NumeroDocumento con
    // TipoDocumento.Rnc) — este campo queda vacío, no se duplica.
    public string? Rnc { get; set; }

    // Cumplimiento KYC/AML (Ley 155-17). Ninguno de estos campos participa del scoring de
    // capacidad de pago — son de debida diligencia, no de crédito.
    public bool EsPep { get; set; }
    public TipoPep? TipoPep { get; set; }
    public bool AdministraFondosPublicos { get; set; }
    public DateOnly? FechaInicioExposicionPep { get; set; }
    public DateOnly? FechaFinExposicionPep { get; set; }

    public bool EsGubernamental { get; set; }

    public int? CategoriaRiesgoId { get; set; }
    public CategoriaRiesgoCliente? CategoriaRiesgo { get; set; }

    public decimal? LimiteCredito { get; set; }

    /// <summary>
    /// Marca AML. No se expone en el alta/edición general del expediente — debe fijarse desde
    /// una acción dedicada que capture <see cref="UsuarioMarcadoSospechosoId"/> y
    /// <see cref="FechaMarcadoSospechoso"/> con el usuario autenticado, igual que
    /// <see cref="SobrescrituraEvaluacion"/> hace con sus propias sobrescrituras.
    /// </summary>
    public bool EnListaSospechosos { get; set; }
    public DateTime? FechaMarcadoSospechoso { get; set; }
    public Guid? UsuarioMarcadoSospechosoId { get; set; }
    public Usuario? UsuarioMarcadoSospechoso { get; set; }
    public string? NotaSospechoso { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public Conyuge? Conyuge { get; set; }
    public ActividadEconomica? ActividadEconomica { get; set; }
    public ICollection<EmpresaParticipacion> EmpresasParticipacion { get; set; } =
        new List<EmpresaParticipacion>();
}
