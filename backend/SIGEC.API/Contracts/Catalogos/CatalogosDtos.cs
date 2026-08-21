using SIGEC.Domain.Entities;

namespace SIGEC.API.Contracts.Catalogos;

public record ProvinciaDto(int Id, string Codigo, string Nombre, bool Activo);
public record MunicipioDto(int Id, string Codigo, string Nombre, bool Activo, int ProvinciaId);
public record SectorDto(int Id, string Codigo, string Nombre, bool Activo, int MunicipioId);
public record MonedaDto(int Id, string Codigo, string Nombre, bool Activo, string Simbolo, bool EsLocal);

public record TipoProductoDto(
    int Id, string Codigo, string Nombre, bool Activo,
    decimal MontoMinimo, decimal MontoMaximo, int PlazoMinimoMeses, int PlazoMaximoMeses,
    decimal TasaAnualDefecto, bool ExigeGarantia, bool AdmiteInicial, decimal PuntajeScoring);

public record DestinoCreditoDto(
    int Id, string Codigo, string Nombre, bool Activo,
    bool BienSeAprecia, bool BienSeConsume, bool SirveComoGarantia, bool GeneraGastosRecurrentes,
    bool EsProductivo, bool EsDiscrecional, bool RiesgoDeterioro, bool PermiteReintegro,
    decimal FactorCapacidad, bool RequiereGarantia, bool RequiereSeguro, bool RequiereEvidenciaUso,
    decimal PuntajeScoring);

public record GrupoGarantiaDto(int Id, string Codigo, string Nombre, bool Activo, decimal PuntajeScoring, decimal CoberturaMinima);
public record TipoGarantiaDto(int Id, string Codigo, string Nombre, bool Activo, bool RequiereTasacion, int? VigenciaTasacionMeses);

public record ClasificacionPrestamoDto(
    int Id, string Codigo, string Nombre, bool Activo,
    int DiasMoraDesde, int? DiasMoraHasta, decimal PorcentajeProvision, decimal? PorcentajeCubierto);

public record CategoriaRiesgoClienteDto(int Id, string Codigo, string Nombre, bool Activo);
public record TipoViviendaDto(int Id, string Codigo, string Nombre, bool Activo);

public record TipoDocumentoDto(
    int Id, string Codigo, string Nombre, bool Activo,
    bool AplicaACliente, bool AplicaASolicitud, bool ObligatorioPorDefecto);

public record SituacionLaboralDto(int Id, string Codigo, string Nombre, bool Activo, decimal PuntajeScoring, decimal? AniosMinimos);
public record TipoRelacionadoDto(int Id, string Codigo, string Nombre, bool Activo, bool ComputaIngresoPorDefecto, bool EsUnicoPorSolicitud);
public record AcreedorDto(int Id, string Codigo, string Nombre, bool Activo, string TipoInstitucion, bool EsInterno);
public record RolDto(int Id, string Codigo, string Nombre, string? Descripcion, bool Activo);
public record PermisoDto(int Id, string Codigo, string Nombre, string Modulo, string? Descripcion, bool Activo);

public static class CatalogosMappingExtensions
{
    public static ProvinciaDto ToDto(this Provincia e) => new(e.Id, e.Codigo, e.Nombre, e.Activo);
    public static MunicipioDto ToDto(this Municipio e) => new(e.Id, e.Codigo, e.Nombre, e.Activo, e.ProvinciaId);
    public static SectorDto ToDto(this Sector e) => new(e.Id, e.Codigo, e.Nombre, e.Activo, e.MunicipioId);
    public static MonedaDto ToDto(this Moneda e) => new(e.Id, e.Codigo, e.Nombre, e.Activo, e.Simbolo, e.EsLocal);

    public static TipoProductoDto ToDto(this TipoProducto e) => new(
        e.Id, e.Codigo, e.Nombre, e.Activo, e.MontoMinimo, e.MontoMaximo, e.PlazoMinimoMeses,
        e.PlazoMaximoMeses, e.TasaAnualDefecto, e.ExigeGarantia, e.AdmiteInicial, e.PuntajeScoring);

    public static DestinoCreditoDto ToDto(this DestinoCredito e) => new(
        e.Id, e.Codigo, e.Nombre, e.Activo, e.BienSeAprecia, e.BienSeConsume, e.SirveComoGarantia,
        e.GeneraGastosRecurrentes, e.EsProductivo, e.EsDiscrecional, e.RiesgoDeterioro, e.PermiteReintegro,
        e.FactorCapacidad, e.RequiereGarantia, e.RequiereSeguro, e.RequiereEvidenciaUso, e.PuntajeScoring);

    public static GrupoGarantiaDto ToDto(this GrupoGarantia e) => new(e.Id, e.Codigo, e.Nombre, e.Activo, e.PuntajeScoring, e.CoberturaMinima);
    public static TipoGarantiaDto ToDto(this TipoGarantia e) => new(e.Id, e.Codigo, e.Nombre, e.Activo, e.RequiereTasacion, e.VigenciaTasacionMeses);

    public static ClasificacionPrestamoDto ToDto(this ClasificacionPrestamo e) => new(
        e.Id, e.Codigo, e.Nombre, e.Activo, e.DiasMoraDesde, e.DiasMoraHasta, e.PorcentajeProvision, e.PorcentajeCubierto);

    public static CategoriaRiesgoClienteDto ToDto(this CategoriaRiesgoCliente e) => new(e.Id, e.Codigo, e.Nombre, e.Activo);
    public static TipoViviendaDto ToDto(this TipoVivienda e) => new(e.Id, e.Codigo, e.Nombre, e.Activo);

    public static TipoDocumentoDto ToDto(this TipoDocumento e) => new(
        e.Id, e.Codigo, e.Nombre, e.Activo, e.AplicaACliente, e.AplicaASolicitud, e.ObligatorioPorDefecto);

    public static SituacionLaboralDto ToDto(this SituacionLaboralCatalogo e) => new(e.Id, e.Codigo, e.Nombre, e.Activo, e.PuntajeScoring, e.AniosMinimos);

    public static TipoRelacionadoDto ToDto(this TipoRelacionado e) => new(
        e.Id, e.Codigo, e.Nombre, e.Activo, e.ComputaIngresoPorDefecto, e.EsUnicoPorSolicitud);

    public static AcreedorDto ToDto(this Acreedor e) => new(e.Id, e.Codigo, e.Nombre, e.Activo, e.TipoInstitucion, e.EsInterno);
    public static RolDto ToDto(this Rol e) => new(e.Id, e.Codigo, e.Nombre, e.Descripcion, e.Activo);
    public static PermisoDto ToDto(this Permiso e) => new(e.Id, e.Codigo, e.Nombre, e.Modulo, e.Descripcion, e.Activo);
}
