using System.Security.Claims;

namespace SIGEC.API.Extensions;

/// <summary>
/// Extrae el Id del usuario autenticado sin reventar: si el JWT no trae el claim esperado o no es
/// un GUID válido, devuelve null en vez de lanzar — el controller decide (401), no una excepción
/// no controlada. Antes vivía duplicado como método privado en cada controller
/// (ConsultasExternasController lo tenía; Prestamos/Clientes usaban Guid.Parse(...)! sin red).
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static Guid? ObtenerUsuarioId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
