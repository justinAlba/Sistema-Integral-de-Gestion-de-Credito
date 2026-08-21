using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;

namespace SIGEC.Infrastructure.Persistence.Seed;

/// <summary>
/// Datos semilla de Fase 2: los 16 catálogos base, el usuario administrador de
/// arranque, el modelo de scoring v2 (docs/MODELO-SEMILLA-v2.md) y la política
/// de crédito v1. Consumido desde los IEntityTypeConfiguration vía HasData().
/// Los valores NO se generan en runtime: son fijos para que la migración sea
/// determinística y reproducible.
/// </summary>
public static class SeedData
{
    private static readonly DateTime FechaSemilla = new(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc);

    // ------------------------------------------------------------------
    // Seguridad: Roles, Permisos, Usuario administrador de arranque
    // ------------------------------------------------------------------

    public static readonly Guid UsuarioAdminId = new("00000000-0000-0000-0000-000000000001");

    /// <summary>
    /// Usuario ADMINISTRADOR de prueba sembrado para poder verificar el login
    /// de punta a punta. Usuario: admin / Contraseña: Admin123!
    /// Hash BCrypt (work factor 11) precalculado para que la semilla sea determinística.
    /// </summary>
    public static Usuario[] Usuarios() =>
    [
        new Usuario
        {
            Id = UsuarioAdminId,
            NombreUsuario = "admin",
            HashContrasena = "$2a$11$HWQnvNdj9DO6zb4LwryjIeBCS2T8n2Fq/zF8OvQ5u66naxG6zclAK",
            Nombres = "Administrador",
            Apellidos = "Del Sistema",
            Email = "admin@sigec.local",
            CodigoEmpleado = "EMP-0001",
            Activo = true,
            FechaCreacion = FechaSemilla,
        },
    ];

    public static Rol[] Roles() =>
    [
        new Rol { Id = 1, Codigo = "ANALISTA", Nombre = "Analista de crédito", Descripcion = "Evalúa solicitudes y captura el expediente del socio.", Activo = true },
        new Rol { Id = 2, Codigo = "SUPERVISOR", Nombre = "Supervisor", Descripcion = "Revisa y puede sobrescribir evaluaciones del analista.", Activo = true },
        new Rol { Id = 3, Codigo = "OFICIAL_CREDITO", Nombre = "Oficial de crédito", Descripcion = "Autoriza desembolsos y gestiona la relación con el socio.", Activo = true },
        new Rol { Id = 4, Codigo = "COMITE", Nombre = "Comité de crédito", Descripcion = "Decide sobre solicitudes que exceden el monto delegado.", Activo = true },
        new Rol { Id = 5, Codigo = "ADMINISTRADOR", Nombre = "Administrador del sistema", Descripcion = "Configura catálogos, productos, cargos/seguros, modelo de scoring, roles y usuarios.", Activo = true },
        // Ampliación de catálogo — ver docs/PLAN-Productos-Cargos-Roles.md §3: el sistema ya
        // cubre cobranza y desembolso como procesos reales (Fase 11/9) pero no tenía un rol
        // operativo propio para quien los ejecuta día a día, distinto del oficial que autoriza.
        new Rol { Id = 6, Codigo = "COBRADOR", Nombre = "Gestor de cobranza", Descripcion = "Gestiona la cola de mora, registra pagos y da seguimiento a promesas de pago.", Activo = true },
        new Rol { Id = 7, Codigo = "CAJERO", Nombre = "Cajero / Ejecutor de desembolso", Descripcion = "Ejecuta desembolsos ya autorizados; no decide sobre solicitudes.", Activo = true },
    ];

    public static Permiso[] Permisos() =>
    [
        new Permiso { Id = 1, Codigo = "Evaluacion.Ver", Nombre = "Ver evaluaciones", Modulo = "Evaluacion", Activo = true },
        new Permiso { Id = 2, Codigo = "Evaluacion.Evaluar", Nombre = "Evaluar solicitudes", Modulo = "Evaluacion", Activo = true },
        new Permiso { Id = 3, Codigo = "Evaluacion.Sobrescribir", Nombre = "Sobrescribir evaluación", Modulo = "Evaluacion", Activo = true },
        new Permiso { Id = 4, Codigo = "Evaluacion.Decidir", Nombre = "Decidir sobre una solicitud", Modulo = "Evaluacion", Activo = true },
        new Permiso { Id = 5, Codigo = "Modelo.Configurar", Nombre = "Configurar modelo de scoring", Modulo = "Modelo", Activo = true },
        new Permiso { Id = 6, Codigo = "Buro.Consultar", Nombre = "Consultar buró de crédito", Modulo = "Buro", Activo = true },
        new Permiso { Id = 7, Codigo = "Desembolso.Autorizar", Nombre = "Autorizar desembolso", Modulo = "Desembolso", Activo = true },
        new Permiso { Id = 8, Codigo = "Catalogos.Administrar", Nombre = "Administrar catálogos", Modulo = "Catalogos", Activo = true },
        new Permiso { Id = 9, Codigo = "Usuarios.Administrar", Nombre = "Administrar usuarios", Modulo = "Usuarios", Activo = true },
        new Permiso { Id = 10, Codigo = "Politica.Configurar", Nombre = "Configurar política de crédito", Modulo = "Politica", Activo = true },
        new Permiso { Id = 11, Codigo = "Cliente.MarcarSospechoso", Nombre = "Marcar/desmarcar cliente en lista de sospechosos (AML)", Modulo = "Cliente", Activo = true },
        // Ampliación por módulo real del sistema — antes sólo cubría el proceso estratégico
        // (fases 1-8); Productos, Cobranza, Renegociación, Reportería y Roles no tenían permiso
        // propio (ver docs/PLAN-Productos-Cargos-Roles.md §3).
        new Permiso { Id = 12, Codigo = "Producto.Administrar", Nombre = "Administrar productos de crédito", Modulo = "Producto", Activo = true },
        new Permiso { Id = 13, Codigo = "CargoSeguro.Administrar", Nombre = "Administrar mantenimiento de cargos y seguros", Modulo = "CargoSeguro", Activo = true },
        new Permiso { Id = 14, Codigo = "Cobranza.Ver", Nombre = "Ver cola de cobranza y préstamos", Modulo = "Cobranza", Activo = true },
        new Permiso { Id = 15, Codigo = "Cobranza.RegistrarPago", Nombre = "Registrar pago de una cuota", Modulo = "Cobranza", Activo = true },
        new Permiso { Id = 16, Codigo = "Cobranza.Gestionar", Nombre = "Gestionar cobranza (notas, promesas de pago)", Modulo = "Cobranza", Activo = true },
        new Permiso { Id = 17, Codigo = "Renegociacion.Gestionar", Nombre = "Gestionar renegociación de préstamos", Modulo = "Renegociacion", Activo = true },
        new Permiso { Id = 18, Codigo = "Reporteria.Ver", Nombre = "Ver reportería histórica", Modulo = "Reporteria", Activo = true },
        new Permiso { Id = 19, Codigo = "Rol.Administrar", Nombre = "Dar de alta o inactivar roles", Modulo = "Rol", Activo = true },
        new Permiso { Id = 20, Codigo = "Prestamo.Ver", Nombre = "Ver préstamos desembolsados", Modulo = "Prestamo", Activo = true },
        new Permiso { Id = 21, Codigo = "Desembolso.Ejecutar", Nombre = "Ejecutar un desembolso ya autorizado", Modulo = "Desembolso", Activo = true },
        new Permiso { Id = 22, Codigo = "Destino.Administrar", Nombre = "Administrar destinos de crédito (finalidades)", Modulo = "Destino", Activo = true },
    ];

    public static RolPermiso[] RolesPermisos() =>
    [
        // ANALISTA
        new RolPermiso { RolId = 1, PermisoId = 1, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 1, PermisoId = 2, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 1, PermisoId = 6, FechaAsignacion = FechaSemilla },
        // SUPERVISOR
        new RolPermiso { RolId = 2, PermisoId = 1, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 2, PermisoId = 3, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 2, PermisoId = 6, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 2, PermisoId = 5, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 2, PermisoId = 11, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 2, PermisoId = 17, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 2, PermisoId = 18, FechaAsignacion = FechaSemilla },
        // OFICIAL_CREDITO
        new RolPermiso { RolId = 3, PermisoId = 1, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 3, PermisoId = 2, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 3, PermisoId = 6, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 3, PermisoId = 7, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 3, PermisoId = 14, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 3, PermisoId = 18, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 3, PermisoId = 20, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 3, PermisoId = 21, FechaAsignacion = FechaSemilla },
        // COMITE
        new RolPermiso { RolId = 4, PermisoId = 1, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 4, PermisoId = 4, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 4, PermisoId = 18, FechaAsignacion = FechaSemilla },
        // ADMINISTRADOR: todos
        new RolPermiso { RolId = 5, PermisoId = 1, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 2, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 3, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 4, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 5, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 6, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 7, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 8, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 9, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 10, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 11, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 12, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 13, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 14, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 15, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 16, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 17, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 18, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 19, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 20, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 21, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 5, PermisoId = 22, FechaAsignacion = FechaSemilla },
        // COBRADOR
        new RolPermiso { RolId = 6, PermisoId = 14, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 6, PermisoId = 15, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 6, PermisoId = 16, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 6, PermisoId = 20, FechaAsignacion = FechaSemilla },
        // CAJERO
        new RolPermiso { RolId = 7, PermisoId = 20, FechaAsignacion = FechaSemilla },
        new RolPermiso { RolId = 7, PermisoId = 21, FechaAsignacion = FechaSemilla },
    ];

    public static UsuarioRol[] UsuariosRoles() =>
    [
        new UsuarioRol { UsuarioId = UsuarioAdminId, RolId = 5, FechaAsignacion = FechaSemilla },
    ];

    // ------------------------------------------------------------------
    // Geografía: Provincias, Municipios, Sectores (subconjunto representativo)
    // ------------------------------------------------------------------

    public static Provincia[] Provincias() =>
    [
        new Provincia { Id = 1, Codigo = "01", Nombre = "Distrito Nacional", Activo = true },
        new Provincia { Id = 2, Codigo = "32", Nombre = "Santo Domingo", Activo = true },
        new Provincia { Id = 3, Codigo = "25", Nombre = "Santiago", Activo = true },
        new Provincia { Id = 4, Codigo = "13", Nombre = "La Vega", Activo = true },
        new Provincia { Id = 5, Codigo = "18", Nombre = "Puerto Plata", Activo = true },
        new Provincia { Id = 6, Codigo = "22", Nombre = "San Cristóbal", Activo = true },
        new Provincia { Id = 7, Codigo = "11", Nombre = "La Altagracia", Activo = true },
        new Provincia { Id = 8, Codigo = "24", Nombre = "San Pedro de Macorís", Activo = true },
        new Provincia { Id = 9, Codigo = "06", Nombre = "Duarte", Activo = true },
        new Provincia { Id = 10, Codigo = "09", Nombre = "Espaillat", Activo = true },
        new Provincia { Id = 11, Codigo = "12", Nombre = "La Romana", Activo = true },
        new Provincia { Id = 12, Codigo = "04", Nombre = "Barahona", Activo = true },
        // Completa las 32 divisiones provinciales (antes sólo 12) — Fase 12, ver
        // docs/PLAN-DESARROLLO.md: el frontend ofrece las 32 en un <select> fijo
        // (PROVINCIAS_RD) y el servicio de Clientes necesita resolver un SectorId
        // real para cada una, no sólo para las que ya tenían demo data.
        new Provincia { Id = 13, Codigo = "02", Nombre = "Azua", Activo = true },
        new Provincia { Id = 14, Codigo = "03", Nombre = "Bahoruco", Activo = true },
        new Provincia { Id = 15, Codigo = "05", Nombre = "Dajabón", Activo = true },
        new Provincia { Id = 16, Codigo = "07", Nombre = "Elías Piña", Activo = true },
        new Provincia { Id = 17, Codigo = "08", Nombre = "El Seibo", Activo = true },
        new Provincia { Id = 18, Codigo = "19", Nombre = "Hato Mayor", Activo = true },
        new Provincia { Id = 19, Codigo = "30", Nombre = "Hermanas Mirabal", Activo = true },
        new Provincia { Id = 20, Codigo = "10", Nombre = "Independencia", Activo = true },
        new Provincia { Id = 21, Codigo = "14", Nombre = "María Trinidad Sánchez", Activo = true },
        new Provincia { Id = 22, Codigo = "28", Nombre = "Monseñor Nouel", Activo = true },
        new Provincia { Id = 23, Codigo = "15", Nombre = "Monte Cristi", Activo = true },
        new Provincia { Id = 24, Codigo = "29", Nombre = "Monte Plata", Activo = true },
        new Provincia { Id = 25, Codigo = "16", Nombre = "Pedernales", Activo = true },
        new Provincia { Id = 26, Codigo = "17", Nombre = "Peravia", Activo = true },
        new Provincia { Id = 27, Codigo = "20", Nombre = "Samaná", Activo = true },
        new Provincia { Id = 28, Codigo = "23", Nombre = "Sánchez Ramírez", Activo = true },
        new Provincia { Id = 29, Codigo = "31", Nombre = "San José de Ocoa", Activo = true },
        new Provincia { Id = 30, Codigo = "21", Nombre = "San Juan", Activo = true },
        new Provincia { Id = 31, Codigo = "26", Nombre = "Santiago Rodríguez", Activo = true },
        new Provincia { Id = 32, Codigo = "27", Nombre = "Valverde", Activo = true },
    ];

    public static Municipio[] Municipios() =>
    [
        // Distrito Nacional
        new Municipio { Id = 1, ProvinciaId = 1, Codigo = "0101", Nombre = "Santo Domingo de Guzmán", Activo = true },
        // Santo Domingo
        new Municipio { Id = 2, ProvinciaId = 2, Codigo = "3201", Nombre = "Santo Domingo Este", Activo = true },
        new Municipio { Id = 3, ProvinciaId = 2, Codigo = "3202", Nombre = "Santo Domingo Norte", Activo = true },
        new Municipio { Id = 4, ProvinciaId = 2, Codigo = "3203", Nombre = "Santo Domingo Oeste", Activo = true },
        new Municipio { Id = 5, ProvinciaId = 2, Codigo = "3204", Nombre = "Boca Chica", Activo = true },
        new Municipio { Id = 6, ProvinciaId = 2, Codigo = "3205", Nombre = "Los Alcarrizos", Activo = true },
        // Santiago
        new Municipio { Id = 7, ProvinciaId = 3, Codigo = "2501", Nombre = "Santiago de los Caballeros", Activo = true },
        new Municipio { Id = 8, ProvinciaId = 3, Codigo = "2502", Nombre = "Tamboril", Activo = true },
        new Municipio { Id = 9, ProvinciaId = 3, Codigo = "2503", Nombre = "Villa González", Activo = true },
        // La Vega
        new Municipio { Id = 10, ProvinciaId = 4, Codigo = "1301", Nombre = "La Vega", Activo = true },
        new Municipio { Id = 11, ProvinciaId = 4, Codigo = "1302", Nombre = "Jarabacoa", Activo = true },
        new Municipio { Id = 12, ProvinciaId = 4, Codigo = "1303", Nombre = "Constanza", Activo = true },
        // Puerto Plata
        new Municipio { Id = 13, ProvinciaId = 5, Codigo = "1801", Nombre = "Puerto Plata", Activo = true },
        new Municipio { Id = 14, ProvinciaId = 5, Codigo = "1802", Nombre = "Sosúa", Activo = true },
        // San Cristóbal
        new Municipio { Id = 15, ProvinciaId = 6, Codigo = "2201", Nombre = "San Cristóbal", Activo = true },
        new Municipio { Id = 16, ProvinciaId = 6, Codigo = "2202", Nombre = "Bajos de Haina", Activo = true },
        // La Altagracia
        new Municipio { Id = 17, ProvinciaId = 7, Codigo = "1101", Nombre = "Salvaleón de Higüey", Activo = true },
        new Municipio { Id = 18, ProvinciaId = 7, Codigo = "1102", Nombre = "Verón-Punta Cana", Activo = true },
        // San Pedro de Macorís
        new Municipio { Id = 19, ProvinciaId = 8, Codigo = "2401", Nombre = "San Pedro de Macorís", Activo = true },
        // Duarte
        new Municipio { Id = 20, ProvinciaId = 9, Codigo = "0601", Nombre = "San Francisco de Macorís", Activo = true },
        // Espaillat
        new Municipio { Id = 21, ProvinciaId = 10, Codigo = "0901", Nombre = "Moca", Activo = true },
        // La Romana
        new Municipio { Id = 22, ProvinciaId = 11, Codigo = "1201", Nombre = "La Romana", Activo = true },
        // Barahona
        new Municipio { Id = 23, ProvinciaId = 12, Codigo = "0401", Nombre = "Barahona", Activo = true },
        // Un municipio (la cabecera provincial) por cada provincia añadida arriba —
        // completa la cascada Provincia→Municipio→Sector para las 32.
        new Municipio { Id = 24, ProvinciaId = 13, Codigo = "0201", Nombre = "Azua de Compostela", Activo = true },
        new Municipio { Id = 25, ProvinciaId = 14, Codigo = "0301", Nombre = "Neiba", Activo = true },
        new Municipio { Id = 26, ProvinciaId = 15, Codigo = "0501", Nombre = "Dajabón", Activo = true },
        new Municipio { Id = 27, ProvinciaId = 16, Codigo = "0701", Nombre = "Comendador", Activo = true },
        new Municipio { Id = 28, ProvinciaId = 17, Codigo = "0801", Nombre = "Santa Cruz de El Seibo", Activo = true },
        new Municipio { Id = 29, ProvinciaId = 18, Codigo = "1901", Nombre = "Hato Mayor del Rey", Activo = true },
        new Municipio { Id = 30, ProvinciaId = 19, Codigo = "3001", Nombre = "Salcedo", Activo = true },
        new Municipio { Id = 31, ProvinciaId = 20, Codigo = "1001", Nombre = "Jimaní", Activo = true },
        new Municipio { Id = 32, ProvinciaId = 21, Codigo = "1401", Nombre = "Nagua", Activo = true },
        new Municipio { Id = 33, ProvinciaId = 22, Codigo = "2801", Nombre = "Bonao", Activo = true },
        new Municipio { Id = 34, ProvinciaId = 23, Codigo = "1501", Nombre = "Monte Cristi", Activo = true },
        new Municipio { Id = 35, ProvinciaId = 24, Codigo = "2901", Nombre = "Monte Plata", Activo = true },
        new Municipio { Id = 36, ProvinciaId = 25, Codigo = "1601", Nombre = "Pedernales", Activo = true },
        new Municipio { Id = 37, ProvinciaId = 26, Codigo = "1701", Nombre = "Baní", Activo = true },
        new Municipio { Id = 38, ProvinciaId = 27, Codigo = "2001", Nombre = "Samaná", Activo = true },
        new Municipio { Id = 39, ProvinciaId = 28, Codigo = "2301", Nombre = "Cotuí", Activo = true },
        new Municipio { Id = 40, ProvinciaId = 29, Codigo = "3101", Nombre = "San José de Ocoa", Activo = true },
        new Municipio { Id = 41, ProvinciaId = 30, Codigo = "2101", Nombre = "San Juan de la Maguana", Activo = true },
        new Municipio { Id = 42, ProvinciaId = 31, Codigo = "2601", Nombre = "San Ignacio de Sabaneta", Activo = true },
        new Municipio { Id = 43, ProvinciaId = 32, Codigo = "2701", Nombre = "Mao", Activo = true },
    ];

    public static Sector[] Sectores() =>
    [
        // Santo Domingo de Guzmán
        new Sector { Id = 1, MunicipioId = 1, Codigo = "010101", Nombre = "Piantini", Activo = true },
        new Sector { Id = 2, MunicipioId = 1, Codigo = "010102", Nombre = "Naco", Activo = true },
        new Sector { Id = 3, MunicipioId = 1, Codigo = "010103", Nombre = "Gazcue", Activo = true },
        new Sector { Id = 4, MunicipioId = 1, Codigo = "010104", Nombre = "Los Ríos", Activo = true },
        new Sector { Id = 5, MunicipioId = 1, Codigo = "010105", Nombre = "Villa Consuelo", Activo = true },
        // Santo Domingo Este
        new Sector { Id = 6, MunicipioId = 2, Codigo = "320101", Nombre = "Los Mina", Activo = true },
        new Sector { Id = 7, MunicipioId = 2, Codigo = "320102", Nombre = "Alma Rosa", Activo = true },
        new Sector { Id = 8, MunicipioId = 2, Codigo = "320103", Nombre = "San Isidro", Activo = true },
        // Santiago de los Caballeros
        new Sector { Id = 9, MunicipioId = 7, Codigo = "250101", Nombre = "Los Jardines", Activo = true },
        new Sector { Id = 10, MunicipioId = 7, Codigo = "250102", Nombre = "Gurabo", Activo = true },
        new Sector { Id = 11, MunicipioId = 7, Codigo = "250103", Nombre = "La Otra Banda", Activo = true },
        // La Vega
        new Sector { Id = 12, MunicipioId = 10, Codigo = "130101", Nombre = "Centro Ciudad", Activo = true },
        new Sector { Id = 13, MunicipioId = 10, Codigo = "130102", Nombre = "Pontón", Activo = true },

        // Sector de respaldo "Centro" — uno por cada municipio que todavía no tenía
        // ninguno (Fase 12: el mapeo Provincia→Municipio→Sector del frontend nunca
        // debe quedarse sin destino). No reemplaza un catastro real: es el mínimo
        // para que la cascada resuelva a un SectorId válido en cualquier municipio.
        new Sector { Id = 14, MunicipioId = 3, Codigo = "320201", Nombre = "Centro", Activo = true },   // Santo Domingo Norte
        new Sector { Id = 15, MunicipioId = 4, Codigo = "320301", Nombre = "Centro", Activo = true },   // Santo Domingo Oeste
        new Sector { Id = 16, MunicipioId = 5, Codigo = "320401", Nombre = "Centro", Activo = true },   // Boca Chica
        new Sector { Id = 17, MunicipioId = 6, Codigo = "320501", Nombre = "Centro", Activo = true },   // Los Alcarrizos
        new Sector { Id = 18, MunicipioId = 8, Codigo = "250201", Nombre = "Centro", Activo = true },   // Tamboril
        new Sector { Id = 19, MunicipioId = 9, Codigo = "250301", Nombre = "Centro", Activo = true },   // Villa González
        new Sector { Id = 20, MunicipioId = 11, Codigo = "130201", Nombre = "Centro", Activo = true },  // Jarabacoa
        new Sector { Id = 21, MunicipioId = 12, Codigo = "130301", Nombre = "Centro", Activo = true },  // Constanza
        new Sector { Id = 22, MunicipioId = 13, Codigo = "180101", Nombre = "Centro", Activo = true },  // Puerto Plata
        new Sector { Id = 23, MunicipioId = 14, Codigo = "180201", Nombre = "Centro", Activo = true },  // Sosúa
        new Sector { Id = 24, MunicipioId = 15, Codigo = "220101", Nombre = "Centro", Activo = true },  // San Cristóbal
        new Sector { Id = 25, MunicipioId = 16, Codigo = "220201", Nombre = "Centro", Activo = true },  // Bajos de Haina
        new Sector { Id = 26, MunicipioId = 17, Codigo = "110101", Nombre = "Centro", Activo = true },  // Salvaleón de Higüey
        new Sector { Id = 27, MunicipioId = 18, Codigo = "110201", Nombre = "Centro", Activo = true },  // Verón-Punta Cana
        new Sector { Id = 28, MunicipioId = 19, Codigo = "240101", Nombre = "Centro", Activo = true },  // San Pedro de Macorís
        new Sector { Id = 29, MunicipioId = 20, Codigo = "060101", Nombre = "Centro", Activo = true },  // San Francisco de Macorís
        new Sector { Id = 30, MunicipioId = 21, Codigo = "090101", Nombre = "Centro", Activo = true },  // Moca
        new Sector { Id = 31, MunicipioId = 22, Codigo = "120101", Nombre = "Centro", Activo = true },  // La Romana
        new Sector { Id = 32, MunicipioId = 23, Codigo = "040101", Nombre = "Centro", Activo = true },  // Barahona

        // Un sector "Centro" por cada municipio nuevo (provincias 13-32).
        new Sector { Id = 33, MunicipioId = 24, Codigo = "020101", Nombre = "Centro", Activo = true },
        new Sector { Id = 34, MunicipioId = 25, Codigo = "030101", Nombre = "Centro", Activo = true },
        new Sector { Id = 35, MunicipioId = 26, Codigo = "050101", Nombre = "Centro", Activo = true },
        new Sector { Id = 36, MunicipioId = 27, Codigo = "070101", Nombre = "Centro", Activo = true },
        new Sector { Id = 37, MunicipioId = 28, Codigo = "080101", Nombre = "Centro", Activo = true },
        new Sector { Id = 38, MunicipioId = 29, Codigo = "190101", Nombre = "Centro", Activo = true },
        new Sector { Id = 39, MunicipioId = 30, Codigo = "300101", Nombre = "Centro", Activo = true },
        new Sector { Id = 40, MunicipioId = 31, Codigo = "100101", Nombre = "Centro", Activo = true },
        new Sector { Id = 41, MunicipioId = 32, Codigo = "140101", Nombre = "Centro", Activo = true },
        new Sector { Id = 42, MunicipioId = 33, Codigo = "280101", Nombre = "Centro", Activo = true },
        new Sector { Id = 43, MunicipioId = 34, Codigo = "150101", Nombre = "Centro", Activo = true },
        new Sector { Id = 44, MunicipioId = 35, Codigo = "290101", Nombre = "Centro", Activo = true },
        new Sector { Id = 45, MunicipioId = 36, Codigo = "160101", Nombre = "Centro", Activo = true },
        new Sector { Id = 46, MunicipioId = 37, Codigo = "170101", Nombre = "Centro", Activo = true },
        new Sector { Id = 47, MunicipioId = 38, Codigo = "200101", Nombre = "Centro", Activo = true },
        new Sector { Id = 48, MunicipioId = 39, Codigo = "230101", Nombre = "Centro", Activo = true },
        new Sector { Id = 49, MunicipioId = 40, Codigo = "310101", Nombre = "Centro", Activo = true },
        new Sector { Id = 50, MunicipioId = 41, Codigo = "210101", Nombre = "Centro", Activo = true },
        new Sector { Id = 51, MunicipioId = 42, Codigo = "260101", Nombre = "Centro", Activo = true },
        new Sector { Id = 52, MunicipioId = 43, Codigo = "270101", Nombre = "Centro", Activo = true },
    ];

    // ------------------------------------------------------------------
    // Monedas
    // ------------------------------------------------------------------

    public static Moneda[] Monedas() =>
    [
        new Moneda { Id = 1, Codigo = "DOP", Nombre = "Peso dominicano", Simbolo = "RD$", EsLocal = true, Activo = true },
        new Moneda { Id = 2, Codigo = "USD", Nombre = "Dólar estadounidense", Simbolo = "US$", EsLocal = false, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Tipos de producto
    // ------------------------------------------------------------------

    public static TipoProducto[] TiposProducto() =>
    [
        new TipoProducto { Id = 1, Codigo = "CONSUMO", Nombre = "Préstamo de consumo", MontoMinimo = 10000, MontoMaximo = 500000, PlazoMinimoMeses = 6, PlazoMaximoMeses = 48, TasaAnualDefecto = 22.0m, TasaMoratoriaDefecto = 36.0m, ExigeGarantia = false, AdmiteInicial = false, PuntajeScoring = 4, Activo = true },
        new TipoProducto { Id = 2, Codigo = "COMERCIAL", Nombre = "Préstamo comercial / capital de trabajo", MontoMinimo = 50000, MontoMaximo = 3000000, PlazoMinimoMeses = 6, PlazoMaximoMeses = 60, TasaAnualDefecto = 18.0m, TasaMoratoriaDefecto = 30.0m, ExigeGarantia = true, AdmiteInicial = false, PuntajeScoring = 4, Activo = true },
        new TipoProducto { Id = 3, Codigo = "HIPOTECARIO", Nombre = "Préstamo hipotecario", MontoMinimo = 500000, MontoMaximo = 15000000, PlazoMinimoMeses = 60, PlazoMaximoMeses = 240, TasaAnualDefecto = 12.5m, TasaMoratoriaDefecto = 18.0m, ExigeGarantia = true, AdmiteInicial = true, PuntajeScoring = 4, Activo = true },
        new TipoProducto { Id = 4, Codigo = "VEHICULAR", Nombre = "Préstamo vehicular", MontoMinimo = 200000, MontoMaximo = 4000000, PlazoMinimoMeses = 12, PlazoMaximoMeses = 72, TasaAnualDefecto = 15.0m, TasaMoratoriaDefecto = 24.0m, ExigeGarantia = true, AdmiteInicial = true, PuntajeScoring = 4, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Cargos y seguros — mantenimiento (ver docs/PLAN-Productos-Cargos-Roles.md §2)
    // ------------------------------------------------------------------

    public static EmpresaProveedora[] EmpresasProveedoras() =>
    [
        new EmpresaProveedora { Id = 1, Nombre = "Seguros Universal, S.A.", TipoEmpresa = Domain.Enums.TipoEmpresaProveedora.Aseguradora, Activo = true, FechaCreacion = FechaSemilla },
        new EmpresaProveedora { Id = 2, Nombre = "La Colonial de Seguros, S.A.", TipoEmpresa = Domain.Enums.TipoEmpresaProveedora.Aseguradora, Activo = true, FechaCreacion = FechaSemilla },
        new EmpresaProveedora { Id = 3, Nombre = "Seguros Reservas, S.A.", TipoEmpresa = Domain.Enums.TipoEmpresaProveedora.Aseguradora, Activo = true, FechaCreacion = FechaSemilla },
        new EmpresaProveedora { Id = 4, Nombre = "Notaría interna — gastos legales", TipoEmpresa = Domain.Enums.TipoEmpresaProveedora.Notaria, Activo = true, FechaCreacion = FechaSemilla },
        new EmpresaProveedora { Id = 5, Nombre = "Institución propia — cargos administrativos", TipoEmpresa = Domain.Enums.TipoEmpresaProveedora.Otro, Activo = true, FechaCreacion = FechaSemilla },
    ];

    public static TipoCargoSeguro[] TiposCargoSeguro() =>
    [
        new TipoCargoSeguro { Id = 1, Codigo = "SEGURO_DESGRAVAMEN", Nombre = "Seguro de desgravamen (vida)", EsSeguro = true, Activo = true, FechaCreacion = FechaSemilla },
        new TipoCargoSeguro { Id = 2, Codigo = "SEGURO_INCENDIO", Nombre = "Seguro contra incendio (bien inmueble)", EsSeguro = true, Activo = true, FechaCreacion = FechaSemilla },
        new TipoCargoSeguro { Id = 3, Codigo = "SEGURO_VEHICULO", Nombre = "Seguro del vehículo financiado", EsSeguro = true, Activo = true, FechaCreacion = FechaSemilla },
        new TipoCargoSeguro { Id = 4, Codigo = "COMISION_APERTURA", Nombre = "Comisión de apertura", EsSeguro = false, Activo = true, FechaCreacion = FechaSemilla },
        new TipoCargoSeguro { Id = 5, Codigo = "GASTOS_LEGALES", Nombre = "Gastos legales / notariales", EsSeguro = false, Activo = true, FechaCreacion = FechaSemilla },
        new TipoCargoSeguro { Id = 6, Codigo = "GASTOS_COBRANZA", Nombre = "Gastos administrativos de cobranza", EsSeguro = false, Activo = true, FechaCreacion = FechaSemilla },
    ];

    /// <summary>Porcentaje aplicado una vez sobre el capital, prorrateado entre las cuotas del
    /// plazo (ver fórmula documentada en docs/PLAN-Productos-Cargos-Roles.md §2). Valores de
    /// referencia razonables para el mercado dominicano — ajustables desde el mantenimiento,
    /// no son un dato regulatorio fijo.</summary>
    public static ConfiguracionCargoSeguro[] ConfiguracionesCargoSeguro() =>
    [
        new ConfiguracionCargoSeguro { Id = 1, TipoCargoSeguroId = 1, EmpresaProveedoraId = 1, Porcentaje = 0.60m, Activo = true, FechaCreacion = FechaSemilla },
        new ConfiguracionCargoSeguro { Id = 2, TipoCargoSeguroId = 1, EmpresaProveedoraId = 2, Porcentaje = 0.55m, Activo = true, FechaCreacion = FechaSemilla },
        new ConfiguracionCargoSeguro { Id = 3, TipoCargoSeguroId = 2, EmpresaProveedoraId = 1, Porcentaje = 0.30m, Activo = true, FechaCreacion = FechaSemilla },
        new ConfiguracionCargoSeguro { Id = 4, TipoCargoSeguroId = 3, EmpresaProveedoraId = 3, Porcentaje = 1.20m, Activo = true, FechaCreacion = FechaSemilla },
        new ConfiguracionCargoSeguro { Id = 5, TipoCargoSeguroId = 4, EmpresaProveedoraId = 5, Porcentaje = 1.00m, Activo = true, FechaCreacion = FechaSemilla },
        new ConfiguracionCargoSeguro { Id = 6, TipoCargoSeguroId = 5, EmpresaProveedoraId = 4, Porcentaje = 0.50m, Activo = true, FechaCreacion = FechaSemilla },
        new ConfiguracionCargoSeguro { Id = 7, TipoCargoSeguroId = 6, EmpresaProveedoraId = 5, Porcentaje = 0.25m, Activo = true, FechaCreacion = FechaSemilla },
    ];

    // ------------------------------------------------------------------
    // Destinos de crédito — factores derivados de la función de §4.4
    // Factor = 1.00 + 0.05 si BienSeAprecia^SirveComoGarantia + 0.05 si EsProductivo
    //               − 0.05 si GeneraGastosRecurrentes − 0.05 si BienSeConsume − 0.03 si EsDiscrecional
    //          acotado a [0.90, 1.05]
    // ------------------------------------------------------------------

    public static DestinoCredito[] DestinosCredito() =>
    [
        new DestinoCredito
        {
            Id = 1, Codigo = "CONSOLIDACION", Nombre = "Consolidación de deudas", Activo = true,
            BienSeAprecia = false, BienSeConsume = false, SirveComoGarantia = false, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = true,
            FactorCapacidad = 1.00m, RequiereGarantia = false, RequiereSeguro = false, RequiereEvidenciaUso = false,
            PuntajeScoring = 4,
        },
        new DestinoCredito
        {
            Id = 2, Codigo = "SOLAR", Nombre = "Adquisición de solar / terreno", Activo = true,
            BienSeAprecia = true, BienSeConsume = false, SirveComoGarantia = true, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 1.05m, RequiereGarantia = true, RequiereSeguro = false, RequiereEvidenciaUso = true,
            PuntajeScoring = 4,
        },
        new DestinoCredito
        {
            Id = 3, Codigo = "VIVIENDA", Nombre = "Adquisición de vivienda", Activo = true,
            BienSeAprecia = true, BienSeConsume = false, SirveComoGarantia = true, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 1.05m, RequiereGarantia = true, RequiereSeguro = true, RequiereEvidenciaUso = true,
            PuntajeScoring = 4,
        },
        new DestinoCredito
        {
            Id = 4, Codigo = "REMODELACION", Nombre = "Remodelación / mejora de vivienda", Activo = true,
            BienSeAprecia = true, BienSeConsume = false, SirveComoGarantia = false, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 1.00m, RequiereGarantia = false, RequiereSeguro = false, RequiereEvidenciaUso = true,
            PuntajeScoring = 3,
        },
        new DestinoCredito
        {
            Id = 5, Codigo = "NEGOCIO", Nombre = "Negocio / capital de trabajo", Activo = true,
            BienSeAprecia = false, BienSeConsume = false, SirveComoGarantia = false, GeneraGastosRecurrentes = false,
            EsProductivo = true, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 1.05m, RequiereGarantia = false, RequiereSeguro = false, RequiereEvidenciaUso = true,
            PuntajeScoring = 3,
        },
        new DestinoCredito
        {
            Id = 6, Codigo = "EDUCACION", Nombre = "Educación", Activo = true,
            BienSeAprecia = false, BienSeConsume = false, SirveComoGarantia = false, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 1.00m, RequiereGarantia = false, RequiereSeguro = false, RequiereEvidenciaUso = true,
            PuntajeScoring = 3,
        },
        new DestinoCredito
        {
            Id = 7, Codigo = "SALUD", Nombre = "Salud / emergencia", Activo = true,
            BienSeAprecia = false, BienSeConsume = false, SirveComoGarantia = false, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 1.00m, RequiereGarantia = false, RequiereSeguro = false, RequiereEvidenciaUso = false,
            PuntajeScoring = 3,
        },
        new DestinoCredito
        {
            Id = 8, Codigo = "VEHICULO", Nombre = "Vehículo", Activo = true,
            BienSeAprecia = false, BienSeConsume = false, SirveComoGarantia = true, GeneraGastosRecurrentes = true,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = true, PermiteReintegro = false,
            FactorCapacidad = 0.95m, RequiereGarantia = true, RequiereSeguro = true, RequiereEvidenciaUso = true,
            PuntajeScoring = 2,
        },
        new DestinoCredito
        {
            Id = 9, Codigo = "CONSUMO", Nombre = "Consumo / gastos personales", Activo = true,
            BienSeAprecia = false, BienSeConsume = true, SirveComoGarantia = false, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = false, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 0.95m, RequiereGarantia = false, RequiereSeguro = false, RequiereEvidenciaUso = false,
            PuntajeScoring = 1,
        },
        new DestinoCredito
        {
            Id = 10, Codigo = "VIAJE", Nombre = "Viaje / vacaciones", Activo = true,
            BienSeAprecia = false, BienSeConsume = true, SirveComoGarantia = false, GeneraGastosRecurrentes = false,
            EsProductivo = false, EsDiscrecional = true, RiesgoDeterioro = false, PermiteReintegro = false,
            FactorCapacidad = 0.92m, RequiereGarantia = false, RequiereSeguro = false, RequiereEvidenciaUso = false,
            PuntajeScoring = 0,
        },
    ];

    // ------------------------------------------------------------------
    // Garantías
    // ------------------------------------------------------------------

    public static GrupoGarantia[] GruposGarantia() =>
    [
        new GrupoGarantia { Id = 1, Codigo = "BIENES_RAICES", Nombre = "Bienes raíces", PuntajeScoring = 3, CoberturaMinima = 1.30m, Activo = true },
        new GrupoGarantia { Id = 2, Codigo = "DEPOSITO_PIGNORADO", Nombre = "Depósito pignorado", PuntajeScoring = 3, CoberturaMinima = 1.00m, Activo = true },
        new GrupoGarantia { Id = 3, Codigo = "VEHICULOS", Nombre = "Vehículos", PuntajeScoring = 2, CoberturaMinima = 1.20m, Activo = true },
        new GrupoGarantia { Id = 4, Codigo = "OTRAS", Nombre = "Otras garantías prendarias", PuntajeScoring = 1, CoberturaMinima = 1.50m, Activo = true },
    ];

    public static TipoGarantia[] TiposGarantia() =>
    [
        new TipoGarantia { Id = 1, Codigo = "HIPOTECARIA", Nombre = "Hipotecaria", RequiereTasacion = true, VigenciaTasacionMeses = 12, Activo = true },
        new TipoGarantia { Id = 2, Codigo = "PRENDARIA", Nombre = "Prendaria", RequiereTasacion = true, VigenciaTasacionMeses = 12, Activo = true },
        new TipoGarantia { Id = 3, Codigo = "FIDUCIARIA", Nombre = "Fiduciaria", RequiereTasacion = false, VigenciaTasacionMeses = null, Activo = true },
        new TipoGarantia { Id = 4, Codigo = "OTRA", Nombre = "Otra", RequiereTasacion = false, VigenciaTasacionMeses = null, Activo = true },
    ];

    /// <summary>Categoría de riesgo del cliente — asignación manual del analista, no calculada.</summary>
    public static CategoriaRiesgoCliente[] CategoriasRiesgoCliente() =>
    [
        new CategoriaRiesgoCliente { Id = 1, Codigo = "BAJO", Nombre = "Bajo", Orden = 1, Activo = true },
        new CategoriaRiesgoCliente { Id = 2, Codigo = "MEDIO", Nombre = "Medio", Orden = 2, Activo = true },
        new CategoriaRiesgoCliente { Id = 3, Codigo = "ALTO", Nombre = "Alto", Orden = 3, Activo = true },
    ];

    public static TipoVivienda[] TiposVivienda() =>
    [
        new TipoVivienda { Id = 1, Codigo = "PROPIA", Nombre = "Propia", Orden = 1, Activo = true },
        new TipoVivienda { Id = 2, Codigo = "FAMILIAR", Nombre = "Familiar", Orden = 2, Activo = true },
        new TipoVivienda { Id = 3, Codigo = "ALQUILADA", Nombre = "Alquilada", Orden = 3, Activo = true },
        new TipoVivienda { Id = 4, Codigo = "OTRA", Nombre = "Otra", Orden = 4, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Clasificación de préstamos (riesgo regulatorio)
    // ------------------------------------------------------------------

    public static ClasificacionPrestamo[] ClasificacionesPrestamo() =>
    [
        new ClasificacionPrestamo { Id = 1, Codigo = "A", Nombre = "Normal", DiasMoraDesde = 0, DiasMoraHasta = 30, PorcentajeProvision = 1.0m, Activo = true },
        new ClasificacionPrestamo { Id = 2, Codigo = "B", Nombre = "Mención especial", DiasMoraDesde = 31, DiasMoraHasta = 60, PorcentajeProvision = 5.0m, Activo = true },
        new ClasificacionPrestamo { Id = 3, Codigo = "C", Nombre = "Subnormal", DiasMoraDesde = 61, DiasMoraHasta = 90, PorcentajeProvision = 20.0m, Activo = true },
        new ClasificacionPrestamo { Id = 4, Codigo = "D", Nombre = "Dudoso cobro", DiasMoraDesde = 91, DiasMoraHasta = 180, PorcentajeProvision = 50.0m, Activo = true },
        new ClasificacionPrestamo { Id = 5, Codigo = "E", Nombre = "Pérdida", DiasMoraDesde = 181, DiasMoraHasta = null, PorcentajeProvision = 100.0m, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Tipos de documento
    // ------------------------------------------------------------------

    public static TipoDocumento[] TiposDocumento() =>
    [
        new TipoDocumento { Id = 1, Codigo = "CEDULA", Nombre = "Cédula de identidad y electoral", AplicaACliente = true, AplicaASolicitud = false, ObligatorioPorDefecto = true, Activo = true },
        new TipoDocumento { Id = 2, Codigo = "ACTA_MATRIMONIO", Nombre = "Acta de matrimonio", AplicaACliente = true, AplicaASolicitud = false, ObligatorioPorDefecto = false, Activo = true },
        new TipoDocumento { Id = 3, Codigo = "CARTA_TRABAJO", Nombre = "Carta de trabajo", AplicaACliente = true, AplicaASolicitud = false, ObligatorioPorDefecto = true, Activo = true },
        new TipoDocumento { Id = 4, Codigo = "ESTADOS_FINANCIEROS", Nombre = "Estados financieros", AplicaACliente = false, AplicaASolicitud = true, ObligatorioPorDefecto = false, Activo = true },
        new TipoDocumento { Id = 5, Codigo = "REFERENCIAS", Nombre = "Referencias personales y comerciales", AplicaACliente = true, AplicaASolicitud = false, ObligatorioPorDefecto = true, Activo = true },
        new TipoDocumento { Id = 6, Codigo = "TASACION", Nombre = "Tasación de garantía", AplicaACliente = false, AplicaASolicitud = true, ObligatorioPorDefecto = false, Activo = true },
        new TipoDocumento { Id = 7, Codigo = "ACTO_GARANTIA", Nombre = "Acto de constitución de garantía", AplicaACliente = false, AplicaASolicitud = true, ObligatorioPorDefecto = false, Activo = true },
        new TipoDocumento { Id = 8, Codigo = "ESTADO_CUENTA", Nombre = "Estado de cuenta bancario", AplicaACliente = true, AplicaASolicitud = false, ObligatorioPorDefecto = true, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Situaciones laborales — puntajes exactos del enunciado
    // ------------------------------------------------------------------

    public static SituacionLaboralCatalogo[] SituacionesLaborales() =>
    [
        new SituacionLaboralCatalogo { Id = 1, Codigo = "ESTABLE", Nombre = "Estable: 2 o más años en la misma empresa", PuntajeScoring = 10, AniosMinimos = 2, Activo = true },
        new SituacionLaboralCatalogo { Id = 2, Codigo = "REGULAR", Nombre = "Regular: menos de 2 años laborando", PuntajeScoring = 6, AniosMinimos = 0, Activo = true },
        new SituacionLaboralCatalogo { Id = 3, Codigo = "DEFICIENTE", Nombre = "Deficiente: ingresos esporádicos, no está laborando", PuntajeScoring = 0, AniosMinimos = null, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Tipos de relacionado
    // ------------------------------------------------------------------

    public static TipoRelacionado[] TiposRelacionado() =>
    [
        new TipoRelacionado { Id = 1, Codigo = "TITULAR", Nombre = "Titular", ComputaIngresoPorDefecto = true, EsUnicoPorSolicitud = true, Activo = true },
        new TipoRelacionado { Id = 2, Codigo = "CODEUDOR", Nombre = "Codeudor", ComputaIngresoPorDefecto = true, EsUnicoPorSolicitud = false, Activo = true },
        new TipoRelacionado { Id = 3, Codigo = "FIADOR", Nombre = "Fiador", ComputaIngresoPorDefecto = false, EsUnicoPorSolicitud = false, Activo = true },
        new TipoRelacionado { Id = 4, Codigo = "AVAL", Nombre = "Aval", ComputaIngresoPorDefecto = false, EsUnicoPorSolicitud = false, Activo = true },
        new TipoRelacionado { Id = 5, Codigo = "CONYUGE", Nombre = "Cónyuge", ComputaIngresoPorDefecto = true, EsUnicoPorSolicitud = true, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Acreedores — bancos dominicanos reales + institución propia
    // ------------------------------------------------------------------

    public static Acreedor[] Acreedores() =>
    [
        new Acreedor { Id = 1, Codigo = "COOP_PROPIA", Nombre = "Cooperativa (institución propia)", TipoInstitucion = "Cooperativa", EsInterno = true, Activo = true },
        new Acreedor { Id = 2, Codigo = "BANRESERVAS", Nombre = "Banco de Reservas de la República Dominicana", TipoInstitucion = "Banco Múltiple", EsInterno = false, Activo = true },
        new Acreedor { Id = 3, Codigo = "POPULAR", Nombre = "Banco Popular Dominicano", TipoInstitucion = "Banco Múltiple", EsInterno = false, Activo = true },
        new Acreedor { Id = 4, Codigo = "BHD", Nombre = "Banco BHD", TipoInstitucion = "Banco Múltiple", EsInterno = false, Activo = true },
        new Acreedor { Id = 5, Codigo = "SCOTIABANK", Nombre = "Scotiabank República Dominicana", TipoInstitucion = "Banco Múltiple", EsInterno = false, Activo = true },
        new Acreedor { Id = 6, Codigo = "SANTA_CRUZ", Nombre = "Banco Santa Cruz", TipoInstitucion = "Banco Múltiple", EsInterno = false, Activo = true },
        new Acreedor { Id = 7, Codigo = "APAP", Nombre = "Asociación Popular de Ahorros y Préstamos", TipoInstitucion = "Asociación de Ahorros y Préstamos", EsInterno = false, Activo = true },
        new Acreedor { Id = 8, Codigo = "ADEMI", Nombre = "Banco ADEMI", TipoInstitucion = "Banco Múltiple", EsInterno = false, Activo = true },
        new Acreedor { Id = 9, Codigo = "CLARO", Nombre = "Claro (Compañía Dominicana de Teléfonos)", TipoInstitucion = "Telecomunicaciones", EsInterno = false, Activo = true },
        new Acreedor { Id = 10, Codigo = "ALTICE", Nombre = "Altice Dominicana", TipoInstitucion = "Telecomunicaciones", EsInterno = false, Activo = true },
    ];

    // ------------------------------------------------------------------
    // Orígenes de dato — determina qué bloquea la evaluación
    // ------------------------------------------------------------------

    public static OrigenDato[] OrigenesDato() =>
    [
        new OrigenDato { Id = 1, Codigo = "EXPEDIENTE", Nombre = "Expediente del socio", BloqueaEvaluacion = true, Descripcion = "Datos KYC del socio. Sin expediente completo no se evalúa.", Activo = true },
        new OrigenDato { Id = 2, Codigo = "CORE", Nombre = "SIGEC", BloqueaEvaluacion = false, Descripcion = "Historial interno de préstamos y cuotas. Si no hay historial, se lee como \"sin historial\".", Activo = true },
        new OrigenDato { Id = 3, Codigo = "BURO", Nombre = "Buró de crédito", BloqueaEvaluacion = true, Descripcion = "Consulta a DataCrédito. Sin consulta vigente no se evalúa.", Activo = true },
        new OrigenDato { Id = 4, Codigo = "SOLICITUD", Nombre = "Solicitud de crédito", BloqueaEvaluacion = true, Descripcion = "Lo que pide el socio: monto, plazo, finalidad.", Activo = true },
        new OrigenDato { Id = 5, Codigo = "GARANTIA", Nombre = "Garantía", BloqueaEvaluacion = false, Descripcion = "Grupo de garantía asignado a la solicitud. Bloquea sólo si el producto exige garantía (condición evaluada por el motor, no por este flag).", Activo = true },
    ];

    // ------------------------------------------------------------------
    // Modelo de scoring semilla v2 (docs/MODELO-SEMILLA-v2.md)
    // ------------------------------------------------------------------

    public static readonly Guid ModeloV2Id = new("20000000-0000-0000-0000-000000000001");

    public static readonly Guid GrupoAId = new("21000000-0000-0000-0000-00000000000a");
    public static readonly Guid GrupoBId = new("21000000-0000-0000-0000-00000000000b");
    public static readonly Guid GrupoCId = new("21000000-0000-0000-0000-00000000000c");
    public static readonly Guid GrupoDId = new("21000000-0000-0000-0000-00000000000d");

    public static ModeloScoring[] ModelosScoring() =>
    [
        new ModeloScoring
        {
            Id = ModeloV2Id,
            NumeroVersion = 2,
            Nombre = "Modelo semilla v2 — capacidad de pago",
            Estado = EstadoModeloScoring.Vigente,
            EsVigente = true,
            PuntajeMaximoTotal = 100,
            FechaPublicacion = FechaSemilla,
            Notas = "Reestructuración de \"evaluar la solicitud\" a \"evaluar la capacidad de pago\": " +
                     "4 grupos (A=35, B=35, C=20, D=10), NoAplica sale del denominador, tramos [inferior, superior).",
            FechaCreacion = FechaSemilla,
            UsuarioCreacionId = UsuarioAdminId,
        },
    ];

    public static GrupoIndicador[] GruposIndicador() =>
    [
        new GrupoIndicador { Id = GrupoAId, ModeloScoringId = ModeloV2Id, Letra = 'A', PuntajeMaximo = 35, Orden = 1, Descripcion = "Capacidad de Pago — ¿le da el bolsillo?" },
        new GrupoIndicador { Id = GrupoBId, ModeloScoringId = ModeloV2Id, Letra = 'B', PuntajeMaximo = 35, Orden = 2, Descripcion = "Voluntad de Pago — ¿paga cuando puede?" },
        new GrupoIndicador { Id = GrupoCId, ModeloScoringId = ModeloV2Id, Letra = 'C', PuntajeMaximo = 20, Orden = 3, Descripcion = "Sostenibilidad de Ingresos — ¿el ingreso se mantiene?" },
        new GrupoIndicador { Id = GrupoDId, ModeloScoringId = ModeloV2Id, Letra = 'D', PuntajeMaximo = 10, Orden = 4, Descripcion = "Otros Criterios — juicio del analista y contexto" },
    ];

    // IDs de variables — usados también por los tramos.
    public static readonly Guid VarCuotaIngresosId = new("22000000-0000-0000-0000-000000000001");
    public static readonly Guid VarExcedenteId = new("22000000-0000-0000-0000-000000000002");
    public static readonly Guid VarValorInicialId = new("22000000-0000-0000-0000-000000000003");
    public static readonly Guid VarScoreCreditoId = new("22000000-0000-0000-0000-000000000004");
    public static readonly Guid VarPeorCastigoId = new("22000000-0000-0000-0000-000000000005");
    public static readonly Guid VarCuotasAtrasadasId = new("22000000-0000-0000-0000-000000000006");
    public static readonly Guid VarAtrasosExternoId = new("22000000-0000-0000-0000-000000000007");
    public static readonly Guid VarAtrasosInternoId = new("22000000-0000-0000-0000-000000000008");
    public static readonly Guid VarSituacionLaboralId = new("22000000-0000-0000-0000-000000000009");
    public static readonly Guid VarMesesExperienciaId = new("22000000-0000-0000-0000-00000000000a");
    public static readonly Guid VarAhorrosId = new("22000000-0000-0000-0000-00000000000b");
    public static readonly Guid VarScoringGarantiaId = new("22000000-0000-0000-0000-00000000000c");
    public static readonly Guid VarFinalidadId = new("22000000-0000-0000-0000-00000000000d");
    public static readonly Guid VarCriterioAnalistaId = new("22000000-0000-0000-0000-00000000000e");

    // Candidatas validadas contra datos reales de Advansys (docs/PLAN-MEJORA-SIGEC-desde-Advansys.md
    // §4) — sembradas INACTIVAS (Activa = false): MotorScoring.Evaluar filtra por Activa antes de
    // todo lo demás, así que no alteran el puntaje del modelo v2 vigente. PuntajeMaximo y tramos
    // son punto de partida sugerido, no una calibración de negocio — quien administre el modelo
    // (CRUD de scoring) los ajusta y activa cuando decida incorporarlas.
    public static readonly Guid VarPatrimonioNetoId = new("22000000-0000-0000-0000-00000000000f");
    public static readonly Guid VarAntiguedadSocioId = new("22000000-0000-0000-0000-000000000010");
    public static readonly Guid VarTipoViviendaId = new("22000000-0000-0000-0000-000000000011");

    /// <summary>
    /// PermiteSobrescritura, variable por variable (Fase 7 — "Sobrescritura: dos candados", §
    /// del plan). Cerrado por defecto: sólo se abre donde el dato automático puede quedar corto
    /// frente a un juicio informado del supervisor, nunca sobre aritmética financiera pura.
    /// Abiertas: SCORE_CREDITO (el corte de banda puede caer injusto cerca del límite),
    /// PEOR_CASTIGO_LEGAL (el buró puede reportar con rezago un caso ya regularizado),
    /// SITUACION_LABORAL (categórica, criterio de estabilidad). Cerradas el resto: CUOTA_INGRESOS
    /// y EXCEDENTE_INGRESOS_GASTOS son cálculo directo de capacidad de pago —sobrescribirlas
    /// sería falsificar el propio motor—, VALOR_INICIAL/CUOTAS_ATRASADAS/ATRASOS/AHORROS son datos
    /// objetivos del expediente o del core, y SCORING_GARANTIA/FINALIDAD son catálogo, no juicio.
    /// </summary>
    public static VariableScoring[] VariablesScoring() =>
    [
        // Grupo A — Capacidad de Pago (35)
        new VariableScoring { Id = VarCuotaIngresosId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoAId, OrigenDatoId = 4, Codigo = "CUOTA_INGRESOS", Nombre = "Cuota / Ingresos (endeudamiento)", Descripcion = "Cuota mensual del préstamo solicitado sobre el ingreso bruto del grupo. Menor es mejor.", PuntajeMaximo = 20, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "% de ingreso", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = true, Orden = 1 },
        new VariableScoring { Id = VarExcedenteId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoAId, OrigenDatoId = 1, Codigo = "EXCEDENTE_INGRESOS_GASTOS", Nombre = "Excedente ingresos vs gastos", Descripcion = "Proporción del ingreso que queda libre tras los gastos declarados en el expediente.", PuntajeMaximo = 10, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "% de excedente", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = true, Orden = 2 },
        new VariableScoring { Id = VarValorInicialId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoAId, OrigenDatoId = 4, Codigo = "VALOR_INICIAL", Nombre = "Valor de inicial", Descripcion = "Inicial aportada por el socio sobre el monto solicitado. No aplica en productos sin inicial.", PuntajeMaximo = 5, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "% del monto", ReglaAplicabilidad = ReglaAplicabilidad.SiAdmiteInicial, PermiteSobrescritura = false, Activa = true, Orden = 3 },

        // Grupo B — Voluntad de Pago (35)
        new VariableScoring { Id = VarScoreCreditoId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoBId, OrigenDatoId = 3, Codigo = "SCORE_CREDITO", Nombre = "Score de Crédito", Descripcion = "Score DataCrédito de la persona evaluada.", PuntajeMaximo = 12, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "puntos (150–950)", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = true, Activa = true, Orden = 1 },
        new VariableScoring { Id = VarPeorCastigoId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoBId, OrigenDatoId = 3, Codigo = "PEOR_CASTIGO_LEGAL", Nombre = "Peor castigo legal", Descripcion = "Máximo del vector de comportamiento en cualquier cuenta del buró.", PuntajeMaximo = 8, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Categorico, UnidadNatural = "código 0–7", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = true, Activa = true, Orden = 2 },
        new VariableScoring { Id = VarCuotasAtrasadasId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoBId, OrigenDatoId = 2, Codigo = "CUOTAS_ATRASADAS_ACTUALES", Nombre = "Cuotas atrasadas actualmente", Descripcion = "Cuotas en mora vigentes en préstamos internos.", PuntajeMaximo = 8, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "cuotas", ReglaAplicabilidad = ReglaAplicabilidad.SiHayHistorialInterno, PermiteSobrescritura = false, Activa = true, Orden = 3 },
        new VariableScoring { Id = VarAtrasosExternoId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoBId, OrigenDatoId = 3, Codigo = "ATRASOS_HISTORIAL_EXTERNO_6M", Nombre = "Atrasos en historial externo (6 meses)", Descripcion = "Cuotas atrasadas históricas reportadas por el buró en los últimos 6 meses.", PuntajeMaximo = 4, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "atrasos", ReglaAplicabilidad = ReglaAplicabilidad.SiBuroReportaCuentas, PermiteSobrescritura = false, Activa = true, Orden = 4 },
        new VariableScoring { Id = VarAtrasosInternoId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoBId, OrigenDatoId = 2, Codigo = "ATRASOS_HISTORIAL_INTERNO_6M", Nombre = "Atrasos en historial interno (6 meses)", Descripcion = "Cuotas atrasadas históricas en préstamos internos, últimos 6 meses.", PuntajeMaximo = 3, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "atrasos", ReglaAplicabilidad = ReglaAplicabilidad.SiHayHistorialInterno, PermiteSobrescritura = false, Activa = true, Orden = 5 },

        // Grupo C — Sostenibilidad de Ingresos (20)
        new VariableScoring { Id = VarSituacionLaboralId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoCId, OrigenDatoId = 1, Codigo = "SITUACION_LABORAL", Nombre = "Situación laboral", Descripcion = "Estabilidad laboral declarada en el expediente.", PuntajeMaximo = 10, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Categorico, UnidadNatural = "categoría", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = true, Activa = true, Orden = 1 },
        new VariableScoring { Id = VarMesesExperienciaId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoCId, OrigenDatoId = 3, Codigo = "MESES_EXPERIENCIA_CREDITICIA", Nombre = "Meses de experiencia crediticia", Descripcion = "Antigüedad del préstamo o tarjeta más antiguo reportado por el buró.", PuntajeMaximo = 5, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "meses", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = true, Orden = 2 },
        new VariableScoring { Id = VarAhorrosId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoCId, OrigenDatoId = 1, Codigo = "AHORROS", Nombre = "Ahorros (en cuotas del préstamo)", Descripcion = "Ahorro disponible del socio, expresado en cuotas equivalentes del préstamo solicitado.", PuntajeMaximo = 5, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "cuotas", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = true, Orden = 3 },

        // Grupo D — Otros Criterios (10)
        new VariableScoring { Id = VarScoringGarantiaId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoDId, OrigenDatoId = 5, Codigo = "SCORING_GARANTIA", Nombre = "Scoring de garantía", Descripcion = "Grupo de garantía asignado a la solicitud. No aplica si el producto no exige garantía.", PuntajeMaximo = 3, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Categorico, UnidadNatural = "grupo de garantía", ReglaAplicabilidad = ReglaAplicabilidad.SiExigeGarantia, PermiteSobrescritura = false, Activa = true, Orden = 1 },
        new VariableScoring { Id = VarFinalidadId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoDId, OrigenDatoId = 4, Codigo = "FINALIDAD", Nombre = "Finalidad del préstamo", Descripcion = "Destino del préstamo elegido por el socio.", PuntajeMaximo = 4, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Categorico, UnidadNatural = "destino", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = true, Orden = 2 },
        new VariableScoring { Id = VarCriterioAnalistaId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoDId, OrigenDatoId = 4, Codigo = "CRITERIO_ANALISTA", Nombre = "Criterio del analista", Descripcion = "La única variable enteramente manual del modelo. Exige justificación escrita cuando se elige CON RESERVAS.", PuntajeMaximo = 3, TipoResolucion = TipoResolucionVariable.Manual, TipoDato = TipoDatoVariable.Categorico, UnidadNatural = "categoría", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = true, Orden = 3 },

        // Candidatas inactivas — ver nota sobre VarPatrimonioNetoId arriba.
        new VariableScoring { Id = VarPatrimonioNetoId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoAId, OrigenDatoId = 1, Codigo = "PATRIMONIO_NETO", Nombre = "Patrimonio neto declarado", Descripcion = "(Efectivo + muebles + inmuebles) − (pasivos) declarado en el expediente. Foto de stock, complementa a EXCEDENTE_INGRESOS_GASTOS que mide flujo. Candidata inactiva — activar y calibrar tramos antes de usar.", PuntajeMaximo = 5, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "RD$ patrimonio neto", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = false, Orden = 4 },
        new VariableScoring { Id = VarAntiguedadSocioId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoCId, OrigenDatoId = 1, Codigo = "ANTIGUEDAD_SOCIO", Nombre = "Antigüedad como socio", Descripcion = "Meses desde Cliente.FechaRegistro. Lealtad/antigüedad interna — distinta de MESES_EXPERIENCIA_CREDITICIA, que es antigüedad en el buró externo. Candidata inactiva — activar y calibrar tramos antes de usar.", PuntajeMaximo = 3, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Numerico, UnidadNatural = "meses", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = false, Orden = 4 },
        new VariableScoring { Id = VarTipoViviendaId, ModeloScoringId = ModeloV2Id, GrupoIndicadorId = GrupoCId, OrigenDatoId = 1, Codigo = "TIPO_VIVIENDA", Nombre = "Tipo de vivienda", Descripcion = "Propia/familiar/alquilada, declarado en el expediente. Estabilidad residencial, complementa a SITUACION_LABORAL. Candidata inactiva — activar y calibrar tramos antes de usar.", PuntajeMaximo = 2, TipoResolucion = TipoResolucionVariable.Automatica, TipoDato = TipoDatoVariable.Categorico, UnidadNatural = "tipo de vivienda", ReglaAplicabilidad = ReglaAplicabilidad.Siempre, PermiteSobrescritura = false, Activa = false, Orden = 5 },
    ];

    public static TramoScoring[] TramosScoring()
    {
        var tramos = new List<TramoScoring>();
        var n = 1;
        Guid NextId() => new($"23000000-0000-0000-0000-{n++:x12}");

        void Rango(Guid varId, decimal? inf, decimal? sup, string etiqueta, decimal puntaje, int orden) =>
            tramos.Add(new TramoScoring
            {
                Id = NextId(), VariableScoringId = varId, Tipo = TipoTramo.Rango,
                LimiteInferior = inf, LimiteSuperior = sup, ValorCategorico = null,
                Etiqueta = etiqueta, Puntaje = puntaje, Orden = orden,
            });

        void Categoria(Guid varId, string valor, string etiqueta, decimal puntaje, int orden) =>
            tramos.Add(new TramoScoring
            {
                Id = NextId(), VariableScoringId = varId, Tipo = TipoTramo.Categorico,
                LimiteInferior = null, LimiteSuperior = null, ValorCategorico = valor,
                Etiqueta = etiqueta, Puntaje = puntaje, Orden = orden,
            });

        // CUOTA_INGRESOS — [inferior, superior)
        Rango(VarCuotaIngresosId, 0, 33, "Buena", 20, 1);
        Rango(VarCuotaIngresosId, 33, 40, "Regular", 14, 2);
        Rango(VarCuotaIngresosId, 40, 50, "Bajo", 6, 3);
        Rango(VarCuotaIngresosId, 50, null, "Deficiente", 0, 4);

        // EXCEDENTE_INGRESOS_GASTOS — % de excedente sobre ingresos (no dado explícito en la
        // semilla; tramos razonables sobre la misma lógica de "menor gasto relativo, mejor").
        Rango(VarExcedenteId, -1000, 5, "Deficiente", 0, 1);
        Rango(VarExcedenteId, 5, 15, "Regular", 4, 2);
        Rango(VarExcedenteId, 15, 30, "Bueno", 7, 3);
        Rango(VarExcedenteId, 30, null, "Excelente", 10, 4);

        // VALOR_INICIAL — % del monto solicitado aportado como inicial.
        Rango(VarValorInicialId, 0, 1, "Sin inicial", 0, 1);
        Rango(VarValorInicialId, 1, 10, "Bajo", 1, 2);
        Rango(VarValorInicialId, 10, 20, "Bueno", 3, 3);
        Rango(VarValorInicialId, 20, null, "Excelente", 5, 4);

        // SCORE_CREDITO — escala DataCrédito 150–950, exacto de la semilla.
        Rango(VarScoreCreditoId, 150, 450, "Riesgo muy alto", 0, 1);
        Rango(VarScoreCreditoId, 450, 600, "Riesgo alto", 3, 2);
        Rango(VarScoreCreditoId, 600, 700, "Riesgo medio", 6, 3);
        Rango(VarScoreCreditoId, 700, 800, "Riesgo bajo", 9, 4);
        Rango(VarScoreCreditoId, 800, null, "Riesgo muy bajo", 12, 5);

        // PEOR_CASTIGO_LEGAL — categórico, código de atraso.
        Categoria(VarPeorCastigoId, "0", "Al día", 8, 1);
        Categoria(VarPeorCastigoId, "1", "30 días", 6, 2);
        Categoria(VarPeorCastigoId, "2", "60 días", 4, 3);
        Categoria(VarPeorCastigoId, "3", "90 días", 2, 4);
        Categoria(VarPeorCastigoId, "4", "120 días o más", 0, 5);
        Categoria(VarPeorCastigoId, "5", "120 días o más", 0, 6);
        Categoria(VarPeorCastigoId, "6", "120 días o más", 0, 7);
        Categoria(VarPeorCastigoId, "7", "Castigada", 0, 8);

        // CUOTAS_ATRASADAS_ACTUALES — cantidad de cuotas en mora vigente.
        Rango(VarCuotasAtrasadasId, 0, 1, "Ninguna", 8, 1);
        Rango(VarCuotasAtrasadasId, 1, 2, "Una", 5, 2);
        Rango(VarCuotasAtrasadasId, 2, 3, "Dos", 2, 3);
        Rango(VarCuotasAtrasadasId, 3, null, "Tres o más", 0, 4);

        // ATRASOS_HISTORIAL_EXTERNO_6M
        Rango(VarAtrasosExternoId, 0, 1, "Ninguno", 4, 1);
        Rango(VarAtrasosExternoId, 1, 2, "Uno", 2, 2);
        Rango(VarAtrasosExternoId, 2, null, "Dos o más", 0, 3);

        // ATRASOS_HISTORIAL_INTERNO_6M
        Rango(VarAtrasosInternoId, 0, 1, "Ninguno", 3, 1);
        Rango(VarAtrasosInternoId, 1, 2, "Uno", 1, 2);
        Rango(VarAtrasosInternoId, 2, null, "Dos o más", 0, 3);

        // SITUACION_LABORAL — categórico, códigos del catálogo SituacionesLaborales.
        Categoria(VarSituacionLaboralId, "ESTABLE", "Estable: 2 o más años en la misma empresa", 10, 1);
        Categoria(VarSituacionLaboralId, "REGULAR", "Regular: menos de 2 años laborando", 6, 2);
        Categoria(VarSituacionLaboralId, "DEFICIENTE", "Deficiente: ingresos esporádicos, no está laborando", 0, 3);

        // MESES_EXPERIENCIA_CREDITICIA
        Rango(VarMesesExperienciaId, 0, 12, "Menos de 1 año", 0, 1);
        Rango(VarMesesExperienciaId, 12, 24, "1 a 2 años", 1, 2);
        Rango(VarMesesExperienciaId, 24, 48, "2 a 4 años", 3, 3);
        Rango(VarMesesExperienciaId, 48, null, "4 años o más", 5, 4);

        // AHORROS — en cuotas equivalentes del préstamo solicitado.
        Rango(VarAhorrosId, 0, 1, "Sin ahorro", 0, 1);
        Rango(VarAhorrosId, 1, 2, "Una cuota", 1, 2);
        Rango(VarAhorrosId, 2, 3, "Dos cuotas", 3, 3);
        Rango(VarAhorrosId, 3, null, "Tres cuotas o más", 5, 4);

        // SCORING_GARANTIA — categórico, códigos del catálogo GruposGarantia.
        Categoria(VarScoringGarantiaId, "BIENES_RAICES", "Bienes raíces", 3, 1);
        Categoria(VarScoringGarantiaId, "DEPOSITO_PIGNORADO", "Depósito pignorado", 3, 2);
        Categoria(VarScoringGarantiaId, "VEHICULOS", "Vehículos", 2, 3);
        Categoria(VarScoringGarantiaId, "OTRAS", "Otras garantías prendarias", 1, 4);

        // FINALIDAD — categórico, códigos del catálogo DestinosCredito.
        Categoria(VarFinalidadId, "CONSOLIDACION", "Consolidación de deudas", 4, 1);
        Categoria(VarFinalidadId, "SOLAR", "Adquisición de solar / terreno", 4, 2);
        Categoria(VarFinalidadId, "VIVIENDA", "Adquisición de vivienda", 4, 3);
        Categoria(VarFinalidadId, "REMODELACION", "Remodelación / mejora", 3, 4);
        Categoria(VarFinalidadId, "NEGOCIO", "Negocio / capital de trabajo", 3, 5);
        Categoria(VarFinalidadId, "EDUCACION", "Educación", 3, 6);
        Categoria(VarFinalidadId, "SALUD", "Salud / emergencia", 3, 7);
        Categoria(VarFinalidadId, "VEHICULO", "Vehículo", 2, 8);
        Categoria(VarFinalidadId, "CONSUMO", "Consumo / gastos personales", 1, 9);
        Categoria(VarFinalidadId, "VIAJE", "Viaje / vacaciones", 0, 10);

        // CRITERIO_ANALISTA — la única variable manual.
        Categoria(VarCriterioAnalistaId, "FAVORABLE", "Favorable: referencias verificadas, sin observaciones", 3, 1);
        Categoria(VarCriterioAnalistaId, "NEUTRO", "Neutro: sin elementos a favor ni en contra", 2, 2);
        Categoria(VarCriterioAnalistaId, "CON_RESERVAS", "Con reservas: hay una observación que el analista quiere dejar constando", 0, 3);

        // Candidatas inactivas — tramos de partida sugeridos, no calibrados (ver nota junto a
        // VarPatrimonioNetoId en VariablesScoring()).
        Rango(VarPatrimonioNetoId, -1_000_000_000, 0, "Patrimonio negativo", 0, 1);
        Rango(VarPatrimonioNetoId, 0, 50_000, "Bajo", 1, 2);
        Rango(VarPatrimonioNetoId, 50_000, 200_000, "Moderado", 3, 3);
        Rango(VarPatrimonioNetoId, 200_000, null, "Alto", 5, 4);

        Rango(VarAntiguedadSocioId, 0, 12, "Menos de 1 año", 0, 1);
        Rango(VarAntiguedadSocioId, 12, 36, "1 a 3 años", 1, 2);
        Rango(VarAntiguedadSocioId, 36, 84, "3 a 7 años", 2, 3);
        Rango(VarAntiguedadSocioId, 84, null, "7 años o más", 3, 4);

        Categoria(VarTipoViviendaId, "PROPIA", "Vivienda propia", 2, 1);
        Categoria(VarTipoViviendaId, "FAMILIAR", "Vivienda familiar", 1, 2);
        Categoria(VarTipoViviendaId, "ALQUILADA", "Vivienda alquilada", 0, 3);
        Categoria(VarTipoViviendaId, "OTRA", "Otra", 0, 4);

        return tramos.ToArray();
    }

    public static BandaRiesgo[] BandasRiesgo() =>
    [
        new BandaRiesgo { Id = new Guid("24000000-0000-0000-0000-000000000001"), ModeloScoringId = ModeloV2Id, Nombre = "Alto riesgo", PorcentajeDesde = 0, PorcentajeHasta = 60, Decision = DecisionBanda.RevisionManual, Color = "#DC2626" },
        new BandaRiesgo { Id = new Guid("24000000-0000-0000-0000-000000000002"), ModeloScoringId = ModeloV2Id, Nombre = "Riesgo moderado", PorcentajeDesde = 60, PorcentajeHasta = 80, Decision = DecisionBanda.AprobacionCondicionada, Color = "#F59E0B" },
        new BandaRiesgo { Id = new Guid("24000000-0000-0000-0000-000000000003"), ModeloScoringId = ModeloV2Id, Nombre = "Bajo riesgo", PorcentajeDesde = 80, PorcentajeHasta = 100, Decision = DecisionBanda.AprobacionAutomatica, Color = "#16A34A" },
    ];

    // ------------------------------------------------------------------
    // Política de crédito v1 (§11 del plan)
    // ------------------------------------------------------------------

    public static readonly Guid PoliticaV1Id = new("25000000-0000-0000-0000-000000000001");

    public static PoliticaCredito[] PoliticasCredito() =>
    [
        new PoliticaCredito
        {
            Id = PoliticaV1Id,
            NumeroVersion = 1,
            EsVigente = true,
            UmbralAprobacion = 60,
            MinimoBaseEvaluable = 70,
            PorcentajeMaxEndeudamiento = 33,
            PorcentajeMaxComprometible = 40,
            FactorDestinoMaximo = 1.05m,
            FactorDestinoMinimo = 0.90m,
            FactorCapacidadBase = 1.00m,
            AjusteFactorAprecioGarantia = 0.05m,
            AjusteFactorProductivo = 0.05m,
            AjusteFactorGastosRecurrentes = -0.05m,
            AjusteFactorConsume = -0.05m,
            AjusteFactorDiscrecional = -0.03m,
            VigenciaBuroDias = 30,
            FechaVigenciaDesde = FechaSemilla,
            FechaVigenciaHasta = null,
            FechaCreacion = FechaSemilla,
            UsuarioCreacionId = UsuarioAdminId,
        },
    ];
}
