using MediatR;
using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Commands.Evaluaciones;

/// <summary>
/// Sobrescritura manual de un indicador automático — el doble candado (§ "Sobrescritura: dos
/// candados" del plan): a nivel de modelo (<c>VariableScoring.PermiteSobrescritura</c>) y a
/// nivel de usuario (permiso <c>Evaluacion.Sobrescribir</c>), verificados los dos en el handler.
/// </summary>
public record SobrescribirDetalleCommand(
    Guid EvaluacionId, Guid DetalleId, SobrescribirDetalleRequest Datos, Guid UsuarioId, IReadOnlyList<string> RolesUsuario)
    : IRequest<EvaluacionDto>;
