using MediatR;
using SIGEC.API.Contracts.Productos;

namespace SIGEC.API.CQRS.Queries.Productos;

/// <summary>Todos los productos, activos e inactivos — el filtro de "sólo activos" (el que usan
/// las pantallas de solicitud) es el que ya sirve <see cref="Controllers.CatalogosController"/>;
/// este listado es el de mantenimiento, para administrar el catálogo completo.</summary>
public record ObtenerProductosQuery() : IRequest<IReadOnlyList<ProductoDto>>;

public record ObtenerProductoPorIdQuery(int Id) : IRequest<ProductoDto>;
