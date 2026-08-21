using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Entities;

namespace SIGEC.API.Contracts.RazonesRechazo;

public record RazonRechazoDto(int Id, string Nombre, bool Activo);

public class CrearRazonRechazoRequest
{
    [Required, MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;
}

public class CambiarEstadoRazonRechazoRequest
{
    public bool Activo { get; set; }
}

public static class RazonRechazoMappingExtensions
{
    public static RazonRechazoDto ToDto(this RazonRechazo r) => new(r.Id, r.Nombre, r.Activo);
}
