using MediatR;
using SIGEC.API.Contracts.Pagos;

namespace SIGEC.API.CQRS.Commands.Pagos;

/// <summary>Etapa 9 del flujo — vida del préstamo. Aplica el pago FIFO sobre las cuotas más antiguas primero.</summary>
public record RegistrarPagoCommand(Guid PrestamoId, RegistrarPagoRequest Datos, Guid UsuarioId) : IRequest<PagoDto>;
