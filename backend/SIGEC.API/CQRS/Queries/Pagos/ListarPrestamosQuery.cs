using MediatR;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.Pagos;
using SIGEC.Domain.Enums;

namespace SIGEC.API.CQRS.Queries.Pagos;

/// <summary>Listado paginado de préstamos — alimenta `PrestamosListPage` y `PagosCobranzaListPage`.
/// `DiasMoraMin`/`DiasMoraMax` traducen el filtro de "tramo de mora" (calculado antes en el
/// navegador) a un rango SQL — ver docs/PLAN-Paginacion-Listados.md § 6.3.</summary>
public record ListarPrestamosQuery(
    int Page = 1,
    int PageSize = 10,
    string? Busqueda = null,
    EstadoPrestamo? Estado = null,
    int? DiasMoraMin = null,
    int? DiasMoraMax = null,
    /// <summary>Excluye Cancelado/Castigado — la cola de cobranza sólo muestra cartera viva por
    /// defecto. Se ignora si <see cref="Estado"/> ya viene fijado a un valor concreto.</summary>
    bool SoloCarteraViva = false
) : IRequest<PagedResult<PrestamoResumenDto>>;

/// <summary>Agregado por tramo de mora de la cartera viva — ver <see cref="ResumenMoraDto"/>.</summary>
public record ObtenerResumenMoraQuery : IRequest<IReadOnlyList<ResumenMoraDto>>;
