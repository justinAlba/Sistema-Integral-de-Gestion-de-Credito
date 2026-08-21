using MediatR;
using SIGEC.API.Contracts.Productos;

namespace SIGEC.API.CQRS.Commands.Productos;

public record CrearProductoCommand(IReadOnlyList<string> RolesUsuario, CrearProductoRequest Datos) : IRequest<ProductoDto>;

public record ActualizarProductoCommand(int Id, IReadOnlyList<string> RolesUsuario, ActualizarProductoRequest Datos) : IRequest<ProductoDto>;

public record CambiarEstadoProductoCommand(int Id, bool Activo, IReadOnlyList<string> RolesUsuario) : IRequest<ProductoDto>;

/// <summary>Reemplaza el set completo de cargos/seguros predefinidos de un producto — mismo
/// patrón "reemplaza, no acumula" que ActualizarPermisosRolCommand.</summary>
public record ActualizarCargosSegurosProductoCommand(
    int ProductoId, IReadOnlyList<ProductoCargoSeguroItem> Items, IReadOnlyList<string> RolesUsuario)
    : IRequest<ProductoDto>;
