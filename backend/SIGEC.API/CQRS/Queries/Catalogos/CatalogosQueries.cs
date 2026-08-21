using MediatR;
using SIGEC.API.Contracts.Catalogos;

namespace SIGEC.API.CQRS.Queries.Catalogos;

public record ObtenerProvinciasQuery : IRequest<IReadOnlyList<ProvinciaDto>>;
public record ObtenerMunicipiosQuery(int? ProvinciaId) : IRequest<IReadOnlyList<MunicipioDto>>;
public record ObtenerSectoresQuery(int? MunicipioId) : IRequest<IReadOnlyList<SectorDto>>;
public record ObtenerMonedasQuery : IRequest<IReadOnlyList<MonedaDto>>;
public record ObtenerTiposProductoQuery : IRequest<IReadOnlyList<TipoProductoDto>>;
public record ObtenerDestinosCreditoQuery : IRequest<IReadOnlyList<DestinoCreditoDto>>;
public record ObtenerGruposGarantiaQuery : IRequest<IReadOnlyList<GrupoGarantiaDto>>;
public record ObtenerTiposGarantiaQuery : IRequest<IReadOnlyList<TipoGarantiaDto>>;
public record ObtenerClasificacionesPrestamoQuery : IRequest<IReadOnlyList<ClasificacionPrestamoDto>>;
public record ObtenerCategoriasRiesgoClienteQuery : IRequest<IReadOnlyList<CategoriaRiesgoClienteDto>>;
public record ObtenerTiposViviendaQuery : IRequest<IReadOnlyList<TipoViviendaDto>>;
public record ObtenerTiposDocumentoQuery : IRequest<IReadOnlyList<TipoDocumentoDto>>;
public record ObtenerSituacionesLaboralesQuery : IRequest<IReadOnlyList<SituacionLaboralDto>>;
public record ObtenerTiposRelacionadoQuery : IRequest<IReadOnlyList<TipoRelacionadoDto>>;
public record ObtenerAcreedoresQuery : IRequest<IReadOnlyList<AcreedorDto>>;
public record ObtenerRolesQuery : IRequest<IReadOnlyList<RolDto>>;
public record ObtenerPermisosQuery : IRequest<IReadOnlyList<PermisoDto>>;
