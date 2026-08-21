using MediatR;
using SIGEC.API.Contracts.CargosSeguros;

namespace SIGEC.API.CQRS.Commands.CargosSeguros;

public record CrearEmpresaProveedoraCommand(IReadOnlyList<string> RolesUsuario, CrearEmpresaProveedoraRequest Datos)
    : IRequest<EmpresaProveedoraDto>;

public record CambiarEstadoEmpresaProveedoraCommand(int Id, bool Activo, IReadOnlyList<string> RolesUsuario)
    : IRequest<EmpresaProveedoraDto>;

public record CrearTipoCargoSeguroCommand(IReadOnlyList<string> RolesUsuario, CrearTipoCargoSeguroRequest Datos)
    : IRequest<TipoCargoSeguroDto>;

public record CambiarEstadoTipoCargoSeguroCommand(int Id, bool Activo, IReadOnlyList<string> RolesUsuario)
    : IRequest<TipoCargoSeguroDto>;

/// <summary>Alta del mantenimiento en sí: el porcentaje para un par (tipo, empresa).</summary>
public record CrearConfiguracionCargoSeguroCommand(IReadOnlyList<string> RolesUsuario, CrearConfiguracionCargoSeguroRequest Datos)
    : IRequest<ConfiguracionCargoSeguroDto>;

public record CambiarEstadoConfiguracionCargoSeguroCommand(int Id, bool Activo, IReadOnlyList<string> RolesUsuario)
    : IRequest<ConfiguracionCargoSeguroDto>;
