using MediatR;
using SIGEC.API.Contracts.Politicas;

namespace SIGEC.API.CQRS.Commands.Politicas;

/// <summary>
/// "Editar" la política de crédito crea una versión nueva y archiva la vigente — nunca se muta
/// una versión ya usada por evaluaciones existentes (las migraciones y el histórico son la
/// fuente de verdad, no se reescribe lo ya decidido).
/// </summary>
public record CrearVersionPoliticaCreditoCommand(
    CrearVersionPoliticaCreditoRequest Datos, Guid UsuarioId, IReadOnlyList<string> RolesUsuario)
    : IRequest<PoliticaCreditoDto>;
