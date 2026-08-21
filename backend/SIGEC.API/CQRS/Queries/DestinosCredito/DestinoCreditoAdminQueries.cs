using MediatR;
using SIGEC.API.Contracts.Catalogos;

namespace SIGEC.API.CQRS.Queries.DestinosCredito;

/// <summary>Todos los destinos, activos e inactivos — el filtro de "sólo activos" (el que usa
/// el selector de la solicitud) es el que ya sirve <see cref="Controllers.CatalogosController"/>;
/// este listado es el de mantenimiento, para administrar el catálogo completo.</summary>
public record ObtenerDestinosCreditoAdminQuery : IRequest<IReadOnlyList<DestinoCreditoDto>>;

public record ObtenerDestinoCreditoPorIdQuery(int Id) : IRequest<DestinoCreditoDto>;
