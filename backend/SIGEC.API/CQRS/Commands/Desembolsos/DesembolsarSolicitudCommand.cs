using MediatR;
using SIGEC.API.Contracts.Desembolsos;

namespace SIGEC.API.CQRS.Commands.Desembolsos;

/// <summary>Etapa 8 del flujo — formalización y desembolso. Nace el Prestamo.</summary>
public record DesembolsarSolicitudCommand(Guid SolicitudId, DesembolsarSolicitudRequest Datos, Guid UsuarioId) : IRequest<PrestamoDto>;
