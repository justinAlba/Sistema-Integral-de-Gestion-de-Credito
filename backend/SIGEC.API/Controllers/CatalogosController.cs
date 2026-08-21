using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.Catalogos;
using SIGEC.API.CQRS.Queries.Catalogos;

namespace SIGEC.API.Controllers;

/// <summary>
/// Sirve los catálogos base del sistema (Fase 2). Todos los endpoints exigen sesión:
/// ningún catálogo de SIGEC es público.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/catalogos")]
public class CatalogosController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("provincias")]
    [ProducesResponseType(typeof(IReadOnlyList<ProvinciaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProvinciaDto>>> Provincias(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerProvinciasQuery(), ct));

    [HttpGet("municipios")]
    [ProducesResponseType(typeof(IReadOnlyList<MunicipioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MunicipioDto>>> Municipios(
        [FromQuery] int? provinciaId, CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerMunicipiosQuery(provinciaId), ct));

    [HttpGet("sectores")]
    [ProducesResponseType(typeof(IReadOnlyList<SectorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SectorDto>>> Sectores(
        [FromQuery] int? municipioId, CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerSectoresQuery(municipioId), ct));

    [HttpGet("monedas")]
    [ProducesResponseType(typeof(IReadOnlyList<MonedaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MonedaDto>>> Monedas(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerMonedasQuery(), ct));

    [HttpGet("tipos-producto")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoProductoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoProductoDto>>> TiposProducto(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerTiposProductoQuery(), ct));

    [HttpGet("destinos-credito")]
    [ProducesResponseType(typeof(IReadOnlyList<DestinoCreditoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DestinoCreditoDto>>> DestinosCredito(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerDestinosCreditoQuery(), ct));

    [HttpGet("grupos-garantia")]
    [ProducesResponseType(typeof(IReadOnlyList<GrupoGarantiaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GrupoGarantiaDto>>> GruposGarantia(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerGruposGarantiaQuery(), ct));

    [HttpGet("tipos-garantia")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoGarantiaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoGarantiaDto>>> TiposGarantia(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerTiposGarantiaQuery(), ct));

    [HttpGet("clasificaciones-prestamo")]
    [ProducesResponseType(typeof(IReadOnlyList<ClasificacionPrestamoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClasificacionPrestamoDto>>> ClasificacionesPrestamo(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerClasificacionesPrestamoQuery(), ct));

    [HttpGet("tipos-documento")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoDocumentoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoDocumentoDto>>> TiposDocumento(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerTiposDocumentoQuery(), ct));

    [HttpGet("categorias-riesgo-cliente")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoriaRiesgoClienteDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoriaRiesgoClienteDto>>> CategoriasRiesgoCliente(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerCategoriasRiesgoClienteQuery(), ct));

    [HttpGet("tipos-vivienda")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoViviendaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoViviendaDto>>> TiposVivienda(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerTiposViviendaQuery(), ct));

    [HttpGet("situaciones-laborales")]
    [ProducesResponseType(typeof(IReadOnlyList<SituacionLaboralDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SituacionLaboralDto>>> SituacionesLaborales(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerSituacionesLaboralesQuery(), ct));

    [HttpGet("tipos-relacionado")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoRelacionadoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoRelacionadoDto>>> TiposRelacionado(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerTiposRelacionadoQuery(), ct));

    [HttpGet("acreedores")]
    [ProducesResponseType(typeof(IReadOnlyList<AcreedorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AcreedorDto>>> Acreedores(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerAcreedoresQuery(), ct));

    [HttpGet("roles")]
    [ProducesResponseType(typeof(IReadOnlyList<RolDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RolDto>>> Roles(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerRolesQuery(), ct));

    [HttpGet("permisos")]
    [ProducesResponseType(typeof(IReadOnlyList<PermisoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PermisoDto>>> Permisos(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerPermisosQuery(), ct));
}
