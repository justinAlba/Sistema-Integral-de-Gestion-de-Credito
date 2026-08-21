using MediatR;
using SIGEC.API.Contracts.Prestamos;

namespace SIGEC.API.CQRS.Queries.Prestamos;

public record ListarDescuentosAutomaticosQuery(Guid PrestamoId) : IRequest<IReadOnlyList<DescuentoAutomaticoDto>>;
