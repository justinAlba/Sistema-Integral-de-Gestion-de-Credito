using MediatR;
using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Commands.ModeloScoring;

public record CrearVersionModeloScoringCommand(
    CrearVersionModeloScoringRequest Datos, Guid UsuarioId, IReadOnlyList<string> RolesUsuario) : IRequest<ModeloScoringDto>;
