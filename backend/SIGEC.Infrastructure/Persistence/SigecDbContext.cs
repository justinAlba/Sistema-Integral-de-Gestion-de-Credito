using Microsoft.EntityFrameworkCore;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core para SIGEC. Actúa como Unit of Work: los handlers de
/// CQRS lo inyectan y consumen directamente (no se usa el patrón Repository).
/// </summary>
public class SigecDbContext : DbContext
{
    public SigecDbContext(DbContextOptions<SigecDbContext> options)
        : base(options)
    {
    }

    // Módulo A — Seguridad
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<RolPermiso> RolesPermisos => Set<RolPermiso>();
    public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();

    // Módulo B — Geografía
    public DbSet<Provincia> Provincias => Set<Provincia>();
    public DbSet<Municipio> Municipios => Set<Municipio>();
    public DbSet<Sector> Sectores => Set<Sector>();

    // Módulo C — Catálogos de negocio
    public DbSet<Moneda> Monedas => Set<Moneda>();
    public DbSet<TipoProducto> TiposProducto => Set<TipoProducto>();
    public DbSet<DestinoCredito> DestinosCredito => Set<DestinoCredito>();
    public DbSet<GrupoGarantia> GruposGarantia => Set<GrupoGarantia>();
    public DbSet<TipoGarantia> TiposGarantia => Set<TipoGarantia>();
    public DbSet<ClasificacionPrestamo> ClasificacionesPrestamo => Set<ClasificacionPrestamo>();
    public DbSet<TipoDocumento> TiposDocumento => Set<TipoDocumento>();
    public DbSet<RequisitoDestino> RequisitosDestino => Set<RequisitoDestino>();
    public DbSet<SituacionLaboralCatalogo> SituacionesLaborales => Set<SituacionLaboralCatalogo>();
    public DbSet<TipoRelacionado> TiposRelacionado => Set<TipoRelacionado>();
    public DbSet<Acreedor> Acreedores => Set<Acreedor>();
    public DbSet<RazonRechazo> RazonesRechazo => Set<RazonRechazo>();
    public DbSet<OrigenDato> OrigenesDato => Set<OrigenDato>();
    public DbSet<CategoriaRiesgoCliente> CategoriasRiesgoCliente => Set<CategoriaRiesgoCliente>();
    public DbSet<TipoVivienda> TiposVivienda => Set<TipoVivienda>();
    public DbSet<EmpresaProveedora> EmpresasProveedoras => Set<EmpresaProveedora>();
    public DbSet<TipoCargoSeguro> TiposCargoSeguro => Set<TipoCargoSeguro>();
    public DbSet<ConfiguracionCargoSeguro> ConfiguracionesCargoSeguro => Set<ConfiguracionCargoSeguro>();
    public DbSet<ProductoCargoSeguro> ProductosCargoSeguro => Set<ProductoCargoSeguro>();

    // Módulo D — Expediente del socio
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conyuge> Conyuges => Set<Conyuge>();
    public DbSet<ActividadEconomica> ActividadesEconomicas => Set<ActividadEconomica>();
    public DbSet<EmpresaParticipacion> EmpresasParticipacion => Set<EmpresaParticipacion>();
    public DbSet<ValidacionCedula> ValidacionesCedula => Set<ValidacionCedula>();

    // Módulo E — Solicitud de crédito
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<CondicionCredito> CondicionesCredito => Set<CondicionCredito>();
    public DbSet<Seguro> Seguros => Set<Seguro>();
    public DbSet<Cargo> Cargos => Set<Cargo>();
    public DbSet<Amortizacion> Amortizaciones => Set<Amortizacion>();
    public DbSet<RelacionadoSolicitud> RelacionadosSolicitud => Set<RelacionadoSolicitud>();
    public DbSet<Garantia> Garantias => Set<Garantia>();
    public DbSet<GarantiaVehiculo> GarantiasVehiculo => Set<GarantiaVehiculo>();
    public DbSet<GarantiaInmueble> GarantiasInmueble => Set<GarantiaInmueble>();
    public DbSet<ConsentimientoBuro> ConsentimientosBuro => Set<ConsentimientoBuro>();

    // Módulo F — Buró de crédito
    public DbSet<ConsultaBuro> ConsultasBuro => Set<ConsultaBuro>();
    public DbSet<CuentaBuro> CuentasBuro => Set<CuentaBuro>();
    public DbSet<ComportamientoCuenta> ComportamientoCuenta => Set<ComportamientoCuenta>();

    // Módulo de Consultas Externas — buró standalone por cédula, fuera del flujo de solicitud.
    public DbSet<ConsultaExternaBuro> ConsultasExternasBuro => Set<ConsultaExternaBuro>();

    // Módulo G — Capacidad de pago y política
    public DbSet<PoliticaCredito> PoliticasCredito => Set<PoliticaCredito>();
    public DbSet<CapacidadPago> CapacidadPago => Set<CapacidadPago>();
    public DbSet<DeudaConsolidada> DeudasConsolidadas => Set<DeudaConsolidada>();
    public DbSet<CuentaExcluidaCarga> CuentasExcluidasCarga => Set<CuentaExcluidaCarga>();

    // Módulo H — Motor de scoring
    public DbSet<ModeloScoring> ModelosScoring => Set<ModeloScoring>();
    public DbSet<GrupoIndicador> GruposIndicador => Set<GrupoIndicador>();
    public DbSet<VariableScoring> VariablesScoring => Set<VariableScoring>();
    public DbSet<TramoScoring> TramosScoring => Set<TramoScoring>();
    public DbSet<BandaRiesgo> BandasRiesgo => Set<BandaRiesgo>();
    public DbSet<Evaluacion> Evaluaciones => Set<Evaluacion>();
    public DbSet<DetalleEvaluacion> DetallesEvaluacion => Set<DetalleEvaluacion>();
    public DbSet<SobrescrituraEvaluacion> SobrescriturasEvaluacion => Set<SobrescrituraEvaluacion>();

    // Módulo I — Decisión
    public DbSet<PropuestaCredito> PropuestasCredito => Set<PropuestaCredito>();

    // Módulo J — Desembolso, préstamo y cobranza
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<ValidacionGarantia> ValidacionesGarantia => Set<ValidacionGarantia>();
    public DbSet<Cuota> Cuotas => Set<Cuota>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<PagoCuota> PagosCuotas => Set<PagoCuota>();
    public DbSet<NotaPrestamo> NotasPrestamo => Set<NotaPrestamo>();
    public DbSet<DescuentoAutomatico> DescuentosAutomaticos => Set<DescuentoAutomatico>();

    // Auditoría transversal
    public DbSet<HistorialCambio> HistorialCambios => Set<HistorialCambio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SigecDbContext).Assembly);
    }
}
