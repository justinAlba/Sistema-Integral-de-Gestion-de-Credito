using MediatR;
using SIGEC.API.Contracts.Garantias;

namespace SIGEC.API.CQRS.Commands.Garantias;

/// <summary>Validación bloqueante previa al desembolso (docs/FLUJO-Solicitud-Credito.md § Etapa 8).</summary>
public record ValidarGarantiaCommand(Guid SolicitudId, Guid GarantiaId, ValidarGarantiaRequest Datos, Guid UsuarioId) : IRequest<ValidacionGarantiaDto>;
