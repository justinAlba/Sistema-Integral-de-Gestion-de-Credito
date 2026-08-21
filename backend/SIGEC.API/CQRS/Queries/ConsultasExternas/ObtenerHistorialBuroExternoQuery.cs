using MediatR;
using SIGEC.API.Contracts.ConsultasExternas;

namespace SIGEC.API.CQRS.Queries.ConsultasExternas;

/// <summary>Histórico de consultas de buró standalone para una cédula, más recientes primero.</summary>
public record ObtenerHistorialBuroExternoQuery(string NumeroCedula) : IRequest<List<ConsultaExternaBuroDto>>;
