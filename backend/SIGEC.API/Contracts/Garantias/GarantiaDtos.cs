using System.ComponentModel.DataAnnotations;

namespace SIGEC.API.Contracts.Garantias;

public class CrearGarantiaRequest
{
    [Required] public int TipoGarantiaId { get; set; }
    [Required] public int GrupoGarantiaId { get; set; }
    [Required, MaxLength(300)] public string Descripcion { get; set; } = string.Empty;
    [Required] public decimal ValorTasado { get; set; }
    public DateOnly? FechaTasacion { get; set; }
    public DateOnly? FechaVencimientoTasacion { get; set; }
    [MaxLength(100)] public string? UbicacionOMatricula { get; set; }

    [MaxLength(50)] public string? IdAlterno { get; set; }
    [MaxLength(300)] public string? DireccionPropiedad { get; set; }
    [MaxLength(50)] public string? NumeroRegistro { get; set; }
    public bool EsNueva { get; set; }
    public DateOnly? FechaRecibida { get; set; }
    public int? AnioConstruccion { get; set; }
    [MaxLength(150)] public string? Propietario { get; set; }
    public Guid? GaranteId { get; set; }
    [MaxLength(260)] public string? CarpetaImagenes { get; set; }
    [MaxLength(1000)] public string? Notas { get; set; }

    public bool Asegurada { get; set; }
    [MaxLength(150)] public string? Aseguradora { get; set; }
    [MaxLength(50)] public string? NumeroPoliza { get; set; }
    public DateOnly? FechaPoliza { get; set; }
    public DateOnly? VencePoliza { get; set; }

    /// <summary>Solo cuando el bien en garantía es un vehículo (pestaña "Garantía de Vehículo").</summary>
    public GarantiaVehiculoRequest? DatosVehiculo { get; set; }

    /// <summary>Solo cuando el bien en garantía es un solar/inmueble (pestaña "Sobre el Solar").</summary>
    public GarantiaInmuebleRequest? DatosInmueble { get; set; }
}

public class GarantiaVehiculoRequest
{
    [MaxLength(50)] public string? Tipo { get; set; }
    [MaxLength(50)] public string? Marca { get; set; }
    [MaxLength(50)] public string? Modelo { get; set; }
    [MaxLength(30)] public string? Color { get; set; }
    public int? Anio { get; set; }

    [MaxLength(50)] public string? Chasis { get; set; }
    [MaxLength(50)] public string? NumeroMotor { get; set; }
    [MaxLength(50)] public string? NumeroSerie { get; set; }
    public DateOnly? EmisionMatricula { get; set; }

    [MaxLength(20)] public string? Placa { get; set; }
    public int? Puertas { get; set; }
    public int? Pasajeros { get; set; }
    public int? Cilindros { get; set; }
    [MaxLength(150)] public string? DuenoMatricula { get; set; }
    [MaxLength(20)] public string? CedulaDuenoMatricula { get; set; }
    public bool EsPropio { get; set; }

    [MaxLength(150)] public string? NombreVendedor { get; set; }
    [MaxLength(200)] public string? DireccionVendedor { get; set; }
    [MaxLength(20)] public string? CedulaVendedor { get; set; }
    public bool RncPersonaFisicaVendedor { get; set; }

    [MaxLength(100)] public string? FinanciadoPor { get; set; }
    [MaxLength(20)] public string? TelefonoVendedor { get; set; }

    public bool CompradoACredito { get; set; }
    public bool MatriculaConOposicion { get; set; }

    public decimal? ValorOrganismoRecaudador { get; set; }
    public decimal? ValorVenta { get; set; }
}

public class GarantiaInmuebleRequest
{
    [MaxLength(30)] public string? NumeroSolar { get; set; }
    [MaxLength(30)] public string? NumeroManzana { get; set; }
    [MaxLength(30)] public string? Porcion { get; set; }
    [MaxLength(30)] public string? NumeroLibro { get; set; }
    [MaxLength(30)] public string? NumeroFolio { get; set; }

    public int? ProvinciaId { get; set; }
    public int? MunicipioId { get; set; }

    [MaxLength(100)] public string? PropiedadesVivienda { get; set; }
    [MaxLength(100)] public string? EstadoVivienda { get; set; }

    public decimal? Extension { get; set; }
    [MaxLength(30)] public string? Parcela { get; set; }
    [MaxLength(30)] public string? DistritoCatastral { get; set; }
    [MaxLength(500)] public string? Limites { get; set; }

    public decimal? ValorTerreno { get; set; }
    public decimal? AreaTerreno { get; set; }
    public decimal? ValorConstruccion { get; set; }
    public decimal? AreaConstruccion { get; set; }
}

public record GarantiaVehiculoDto(
    string? Tipo, string? Marca, string? Modelo, string? Color, int? Anio,
    string? Chasis, string? NumeroMotor, string? NumeroSerie, DateOnly? EmisionMatricula,
    string? Placa, int? Puertas, int? Pasajeros, int? Cilindros, string? DuenoMatricula, string? CedulaDuenoMatricula, bool EsPropio,
    string? NombreVendedor, string? DireccionVendedor, string? CedulaVendedor, bool RncPersonaFisicaVendedor,
    string? FinanciadoPor, string? TelefonoVendedor, bool CompradoACredito, bool MatriculaConOposicion,
    decimal? ValorOrganismoRecaudador, decimal? ValorVenta);

public record GarantiaInmuebleDto(
    string? NumeroSolar, string? NumeroManzana, string? Porcion, string? NumeroLibro, string? NumeroFolio,
    int? ProvinciaId, string? ProvinciaNombre, int? MunicipioId, string? MunicipioNombre,
    string? PropiedadesVivienda, string? EstadoVivienda,
    decimal? Extension, string? Parcela, string? DistritoCatastral, string? Limites,
    decimal? ValorTerreno, decimal? AreaTerreno, decimal? ValorConstruccion, decimal? AreaConstruccion);

public record GarantiaDto(
    Guid Id, Guid SolicitudId, int TipoGarantiaId, string TipoGarantiaNombre, int GrupoGarantiaId, string GrupoGarantiaNombre,
    string Descripcion, decimal ValorTasado, DateOnly? FechaTasacion, DateOnly? FechaVencimientoTasacion, string Estado,
    string? IdAlterno, string? DireccionPropiedad, string? NumeroRegistro, bool EsNueva, DateOnly? FechaRecibida,
    int? AnioConstruccion, string? Propietario, Guid? GaranteId, string? GaranteNombre, string? CarpetaImagenes, string? Notas,
    bool Asegurada, string? Aseguradora, string? NumeroPoliza, DateOnly? FechaPoliza, DateOnly? VencePoliza,
    GarantiaVehiculoDto? DatosVehiculo, GarantiaInmuebleDto? DatosInmueble);

/// <summary>
/// <c>DocumentacionCompleta</c> se confirma a mano por ahora: el checklist automático de
/// documentos por destino (<c>RequisitoDestino</c>) es del módulo Documentos, fuera del
/// alcance de esta fase — se deja aquí como confirmación explícita del oficial, no implícita.
/// </summary>
public record ValidarGarantiaRequest(bool DocumentacionCompleta, string? Observaciones);

public record ValidacionGarantiaDto(
    Guid Id, Guid GarantiaId, bool Existe, bool TasacionVigente, bool CubreMonto, bool DocumentacionCompleta,
    bool Aprobada, string? Observaciones, DateTime FechaValidacion);
