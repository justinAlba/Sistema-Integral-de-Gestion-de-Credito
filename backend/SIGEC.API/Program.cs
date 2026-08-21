using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SIGEC.API.Middleware;
using SIGEC.API.Services;
using SIGEC.Domain.Interfaces;
using SIGEC.Infrastructure.Persistence;
using SIGEC.Infrastructure.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// EF Core - SQL Server 2022 (ver appsettings.json para la cadena de conexión)
builder.Services.AddDbContext<SigecDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// MediatR - CQRS (los handlers viven en CQRS/Handlers y acceden al DbContext directamente)
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// JWT: la clave de firma viene de configuración (Jwt:Key), nunca se genera en runtime.
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Key en appsettings.");
var jwtIssuer = jwtSection["Issuer"] ?? "SIGEC";
var jwtAudience = jwtSection["Audience"] ?? "SIGEC";

builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

// Buró simulado (Fase 4). Un solo Replace por IProveedorBuro cuando exista la integración
// real con DataCrédito: el resto del sistema depende sólo del contrato IProveedorBuro.
builder.Services.AddScoped<IProveedorBuro, BuroSimulado>();

// Stub de JCE (Fase 10). Un solo Replace por IValidadorIdentidadJce cuando exista la conexión
// real: el validador local del dígito verificador es matemática pura y no depende de esto.
builder.Services.AddScoped<IValidadorIdentidadJce, ValidadorIdentidadJceStub>();
builder.Services.AddScoped<SIGEC.API.CQRS.Handlers.Identidad.ValidacionCedulaService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
        };
    });

builder.Services.AddAuthorization();

// Traduce DomainException (ver SIGEC.Domain.Exceptions) a respuestas HTTP ProblemDetails.
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

// CORS para el frontend en desarrollo (Vite). Ajustar el origen en producción.
const string FrontendCorsPolicy = "FrontendCorsPolicy";
var origenesConfigurados =
    builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
        ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod();

        if (builder.Environment.IsDevelopment())
        {
            // El puerto de Vite cambia según cuál esté libre (ver dev.ps1), así que en
            // desarrollo se acepta cualquier puerto en localhost/127.0.0.1 o en una IP
            // privada de LAN (para levantar con `.\dev.ps1 -Lan` y que otra máquina de
            // la red pruebe el ambiente). Cors:AllowedOrigins en appsettings.Development.json
            // permite sumar un origen puntual que no caiga en esos rangos (p. ej. una IP
            // de VPN/Tailscale).
            policy.SetIsOriginAllowed(origin =>
                Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                && (uri.Host == "localhost"
                    || uri.Host == "127.0.0.1"
                    || EsIpPrivadaDeLan(uri.Host)
                    || origenesConfigurados.Contains(origin)));
        }
        else
        {
            policy.WithOrigins(origenesConfigurados);
        }
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// En desarrollo el perfil http no expone puerto HTTPS; redirigir rompería las
// llamadas del frontend.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors(FrontendCorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Rangos RFC1918 (10.0.0.0/8, 172.16.0.0/12, 192.168.0.0/16): permite en desarrollo que
// otra máquina de la LAN llegue a la API cuando se levanta con `.\dev.ps1 -Lan`.
static bool EsIpPrivadaDeLan(string host)
{
    if (!System.Net.IPAddress.TryParse(host, out var ip)
        || ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
    {
        return false;
    }

    var octetos = ip.GetAddressBytes();
    return octetos[0] == 10
        || (octetos[0] == 172 && octetos[1] is >= 16 and <= 31)
        || (octetos[0] == 192 && octetos[1] == 168);
}
