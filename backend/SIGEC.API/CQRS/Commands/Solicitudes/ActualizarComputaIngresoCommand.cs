using MediatR;
using SIGEC.API.Contracts.Solicitudes;

namespace SIGEC.API.CQRS.Commands.Solicitudes;

/// <summary>Ajusta quiénes computan ingreso con la solicitud ya en evaluación (EnProceso/Analisis).</summary>
public record ActualizarComputaIngresoCommand(Guid SolicitudId, ActualizarComputaIngresoRequest Datos) : IRequest<SolicitudDto>;
