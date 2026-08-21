using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Auth;
using SIGEC.API.CQRS.Commands.Auth;
using SIGEC.API.Services;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Auth;

public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly SigecDbContext _db;
    private readonly IJwtTokenService _tokenService;

    public LoginHandler(SigecDbContext db, IJwtTokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var nombreUsuario = request.Request.NombreUsuario.Trim();

        var usuario = await _db.Usuarios
            .Include(u => u.UsuariosRoles)
            .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, cancellationToken);

        if (usuario is null || !usuario.Activo)
        {
            throw new CredencialesInvalidasException();
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Request.Contrasena, usuario.HashContrasena))
        {
            usuario.IntentosFallidos += 1;
            await _db.SaveChangesAsync(cancellationToken);
            throw new CredencialesInvalidasException();
        }

        usuario.IntentosFallidos = 0;
        usuario.FechaUltimoAcceso = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        var codigosRoles = usuario.UsuariosRoles.Select(ur => ur.Rol.Codigo).ToList();
        var token = _tokenService.GenerarToken(usuario, codigosRoles);

        return new LoginResponse(
            token,
            DateTime.UtcNow.AddHours(8),
            new UsuarioAutenticadoDto(
                usuario.Id,
                usuario.NombreUsuario,
                usuario.Nombres,
                usuario.Apellidos,
                usuario.Email,
                codigosRoles));
    }
}
