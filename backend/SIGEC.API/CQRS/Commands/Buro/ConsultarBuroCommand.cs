using MediatR;
using SIGEC.API.Contracts.Buro;

namespace SIGEC.API.CQRS.Commands.Buro;

/// <summary>
/// Consulta (o reutiliza) el reporte de buró del cliente titular de la solicitud.
/// Ver <c>ConsultarBuroHandler</c> para la lógica de vigencia/reutilización.
/// </summary>
public record ConsultarBuroCommand(Guid SolicitudId) : IRequest<ConsultaBuroDto>;
