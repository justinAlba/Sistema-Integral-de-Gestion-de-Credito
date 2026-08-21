using MediatR;
using SIGEC.API.Contracts.Prestamos;

namespace SIGEC.API.CQRS.Commands.Prestamos;

public record CrearDescuentoAutomaticoCommand(Guid PrestamoId, CrearDescuentoAutomaticoRequest Datos, Guid UsuarioId)
    : IRequest<DescuentoAutomaticoDto>;

public record DesactivarDescuentoAutomaticoCommand(Guid PrestamoId, Guid DescuentoId, Guid UsuarioId)
    : IRequest<DescuentoAutomaticoDto>;
