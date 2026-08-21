namespace SIGEC.API.Contracts.Auth;

public record LoginRequest(string NombreUsuario, string Contrasena);

public record LoginResponse(string Token, DateTime ExpiraEn, UsuarioAutenticadoDto Usuario);

public record UsuarioAutenticadoDto(
    Guid Id,
    string NombreUsuario,
    string Nombres,
    string Apellidos,
    string Email,
    IReadOnlyList<string> Roles);
