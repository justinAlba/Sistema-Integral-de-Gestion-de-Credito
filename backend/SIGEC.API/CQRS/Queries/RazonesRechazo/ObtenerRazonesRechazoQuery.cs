using MediatR;
using SIGEC.API.Contracts.RazonesRechazo;

namespace SIGEC.API.CQRS.Queries.RazonesRechazo;

/// <summary>Todas las razones de rechazo (incluye inactivas) — el admin las lista todas; el modal de rechazo filtra por Activo en el cliente.</summary>
public record ObtenerRazonesRechazoQuery : IRequest<IReadOnlyList<RazonRechazoDto>>;
