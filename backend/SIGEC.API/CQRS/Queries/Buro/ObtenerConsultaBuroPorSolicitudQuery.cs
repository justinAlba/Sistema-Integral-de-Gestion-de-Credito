using MediatR;
using SIGEC.API.Contracts.Buro;

namespace SIGEC.API.CQRS.Queries.Buro;

/// <summary>Última consulta de buró de la solicitud (haya vencido o no — a diferencia de la reutilización en ConsultarBuroHandler, esto es sólo lectura).</summary>
public record ObtenerConsultaBuroPorSolicitudQuery(Guid SolicitudId) : IRequest<ConsultaBuroDto>;
