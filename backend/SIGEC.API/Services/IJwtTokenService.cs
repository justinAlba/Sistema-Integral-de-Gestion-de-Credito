using SIGEC.Domain.Entities;

namespace SIGEC.API.Services;

/// <summary>Genera el JWT de sesión a partir de un usuario autenticado y sus roles.</summary>
public interface IJwtTokenService
{
    /// <summary>Token firmado con claims mínimos (sub=UsuarioId, roles) y expiración de 8 horas.</summary>
    string GenerarToken(Usuario usuario, IReadOnlyList<string> codigosRoles);
}
