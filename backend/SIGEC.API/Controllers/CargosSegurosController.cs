using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.API.Contracts.CargosSeguros;
using SIGEC.API.Contracts.Common;
using SIGEC.API.CQRS.Commands.CargosSeguros;
using SIGEC.API.CQRS.Queries.CargosSeguros;

namespace SIGEC.API.Controllers;

/// <summary>
/// Mantenimiento de cargos y seguros (ver docs/PLAN-Productos-Cargos-Roles.md §2): empresas
/// proveedoras, tipos de cargo/seguro y la configuración de porcentaje por par (tipo, empresa).
/// El cálculo (capital × % / plazo) es de sólo lectura — lo persiste el desembolso real
/// (DesembolsarSolicitudHandler), esto sólo previsualiza.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1")]
public class CargosSegurosController : ControllerBase
{
    private readonly IMediator _mediator;
    public CargosSegurosController(IMediator mediator) => _mediator = mediator;

    // Empresas proveedoras -------------------------------------------------

    [HttpGet("empresas-proveedoras")]
    [ProducesResponseType(typeof(IReadOnlyList<EmpresaProveedoraDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EmpresaProveedoraDto>>> ListarEmpresas(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerEmpresasProveedorasQuery(), ct));

    [HttpPost("empresas-proveedoras")]
    [ProducesResponseType(typeof(EmpresaProveedoraDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmpresaProveedoraDto>> CrearEmpresa([FromBody] CrearEmpresaProveedoraRequest request, CancellationToken ct)
    {
        var creada = await _mediator.Send(new CrearEmpresaProveedoraCommand(RolesActuales(), request), ct);
        return StatusCode(StatusCodes.Status201Created, creada);
    }

    [HttpPatch("empresas-proveedoras/{id:int}/estado")]
    [ProducesResponseType(typeof(EmpresaProveedoraDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpresaProveedoraDto>> CambiarEstadoEmpresa(int id, [FromBody] CambiarEstadoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CambiarEstadoEmpresaProveedoraCommand(id, request.Activo, RolesActuales()), ct));

    // Tipos de cargo/seguro -------------------------------------------------

    [HttpGet("tipos-cargo-seguro")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoCargoSeguroDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoCargoSeguroDto>>> ListarTipos(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerTiposCargoSeguroQuery(), ct));

    [HttpPost("tipos-cargo-seguro")]
    [ProducesResponseType(typeof(TipoCargoSeguroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TipoCargoSeguroDto>> CrearTipo([FromBody] CrearTipoCargoSeguroRequest request, CancellationToken ct)
    {
        var creado = await _mediator.Send(new CrearTipoCargoSeguroCommand(RolesActuales(), request), ct);
        return StatusCode(StatusCodes.Status201Created, creado);
    }

    [HttpPatch("tipos-cargo-seguro/{id:int}/estado")]
    [ProducesResponseType(typeof(TipoCargoSeguroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TipoCargoSeguroDto>> CambiarEstadoTipo(int id, [FromBody] CambiarEstadoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CambiarEstadoTipoCargoSeguroCommand(id, request.Activo, RolesActuales()), ct));

    // Configuración (el mantenimiento en sí) --------------------------------

    [HttpGet("configuraciones-cargo-seguro")]
    [ProducesResponseType(typeof(IReadOnlyList<ConfiguracionCargoSeguroDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ConfiguracionCargoSeguroDto>>> ListarConfiguraciones(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObtenerConfiguracionesCargoSeguroQuery(), ct));

    [HttpPost("configuraciones-cargo-seguro")]
    [ProducesResponseType(typeof(ConfiguracionCargoSeguroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ConfiguracionCargoSeguroDto>> CrearConfiguracion(
        [FromBody] CrearConfiguracionCargoSeguroRequest request, CancellationToken ct)
    {
        var creada = await _mediator.Send(new CrearConfiguracionCargoSeguroCommand(RolesActuales(), request), ct);
        return StatusCode(StatusCodes.Status201Created, creada);
    }

    [HttpPatch("configuraciones-cargo-seguro/{id:int}/estado")]
    [ProducesResponseType(typeof(ConfiguracionCargoSeguroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConfiguracionCargoSeguroDto>> CambiarEstadoConfiguracion(
        int id, [FromBody] CambiarEstadoRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CambiarEstadoConfiguracionCargoSeguroCommand(id, request.Activo, RolesActuales()), ct));

    /// <summary>Previsualiza el monto mensual sin persistir nada.</summary>
    [HttpPost("configuraciones-cargo-seguro/calcular")]
    [ProducesResponseType(typeof(CalculoCargoSeguroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CalculoCargoSeguroDto>> Calcular([FromBody] CalcularCargoSeguroRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new CalcularCargoSeguroQuery(request), ct));

    private List<string> RolesActuales() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
