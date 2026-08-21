using MediatR;
using SIGEC.API.Contracts.ConsultasExternas;

namespace SIGEC.API.CQRS.Commands.ConsultasExternas;

/// <summary>
/// Consulta el buró de una cédula fuera del flujo de solicitud — para exploración/análisis
/// puntual, no para alimentar el motor de capacidad de pago (eso sigue pasando por
/// <c>ConsultarBuroCommand</c>, atado a solicitud + consentimiento).
/// </summary>
public record ConsultarBuroExternoCommand(ConsultarBuroExternoRequest Datos, Guid? UsuarioId) : IRequest<ConsultaExternaBuroDto>;
