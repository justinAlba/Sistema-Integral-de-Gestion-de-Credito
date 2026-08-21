using MediatR;
using SIGEC.API.Contracts.Identidad;

namespace SIGEC.API.CQRS.Commands.Identidad;

/// <summary>Validación standalone, independiente del alta de cliente — para verificar una cédula antes de abrir el expediente.</summary>
public record ValidarCedulaCommand(ValidarCedulaRequest Datos) : IRequest<ValidacionCedulaDto>;
