namespace SIGEC.API.Contracts.Common;

public record HistorialCambioDto(
    Guid Id, string EntidadTipo, Guid EntidadId, string Campo,
    string? ValorAnterior, string? ValorNuevo, DateTime Fecha, Guid UsuarioId, string? Motivo);

public static class HistorialCambioMappingExtensions
{
    public static HistorialCambioDto ToDto(this Domain.Entities.HistorialCambio h) => new(
        h.Id, h.EntidadTipo, h.EntidadId, h.Campo, h.ValorAnterior, h.ValorNuevo, h.Fecha, h.UsuarioId, h.Motivo);
}
