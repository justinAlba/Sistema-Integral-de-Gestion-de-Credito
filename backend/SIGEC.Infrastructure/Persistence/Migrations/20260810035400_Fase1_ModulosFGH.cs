using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase1_ModulosFGH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsultasBuro",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsentimientoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Proveedor = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    FechaConsulta = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    MonedaLocalId = table.Column<int>(type: "int", nullable: false),
                    TasaCambio = table.Column<decimal>(type: "decimal(9,4)", nullable: false, defaultValue: 1.0000m),
                    RespuestaCruda = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CantidadCuentas = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsultasBuro", x => x.Id);
                    table.CheckConstraint("CK_ConsultasBuro_Score", "[Score] BETWEEN 150 AND 950");
                    table.ForeignKey(
                        name: "FK_ConsultasBuro_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsultasBuro_ConsentimientosBuro_ConsentimientoId",
                        column: x => x.ConsentimientoId,
                        principalTable: "ConsentimientosBuro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsultasBuro_Monedas_MonedaLocalId",
                        column: x => x.MonedaLocalId,
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsultasBuro_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsultasBuro_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsultasBuro_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ModelosScoring",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroVersion = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    EsVigente = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PuntajeMaximoTotal = table.Column<decimal>(type: "decimal(9,2)", nullable: false, defaultValue: 100m),
                    FechaPublicacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaArchivado = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notas = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModelosScoring", x => x.Id);
                    table.CheckConstraint("CK_ModelosScoring_Estado", "[Estado] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_ModelosScoring_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ModelosScoring_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PoliticasCredito",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroVersion = table.Column<int>(type: "int", nullable: false),
                    EsVigente = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UmbralAprobacion = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    MinimoBaseEvaluable = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    PorcentajeMaxEndeudamiento = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    PorcentajeMaxComprometible = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    FactorDestinoMaximo = table.Column<decimal>(type: "decimal(9,4)", nullable: false, defaultValue: 1.05m),
                    VigenciaBuroDias = table.Column<int>(type: "int", nullable: false, defaultValue: 30),
                    MontoMaximoSinComite = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FechaVigenciaDesde = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaVigenciaHasta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoliticasCredito", x => x.Id);
                    table.CheckConstraint("CK_PoliticasCredito_MaxComprometible", "[PorcentajeMaxComprometible] BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_PoliticasCredito_MaxEndeudamiento", "[PorcentajeMaxEndeudamiento] BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_PoliticasCredito_Umbral", "[UmbralAprobacion] BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_PoliticasCredito_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PoliticasCredito_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CuentasBuro",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsultaBuroId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AcreedorId = table.Column<int>(type: "int", nullable: false),
                    TipoProducto = table.Column<int>(type: "int", nullable: false),
                    NumeroCuenta = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MonedaId = table.Column<int>(type: "int", nullable: false),
                    LimiteCredito = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BalanceActual = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    BalanceEnMora = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CuotaMinima = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    FechaApertura = table.Column<DateOnly>(type: "date", nullable: true),
                    FechaCierre = table.Column<DateOnly>(type: "date", nullable: true),
                    Estatus = table.Column<int>(type: "int", nullable: false),
                    MontoMaximoAprobado = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EstaSaldada = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuentasBuro", x => x.Id);
                    table.CheckConstraint("CK_CuentasBuro_Estatus", "[Estatus] BETWEEN 1 AND 6");
                    table.CheckConstraint("CK_CuentasBuro_TipoProducto", "[TipoProducto] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_CuentasBuro_Acreedores_AcreedorId",
                        column: x => x.AcreedorId,
                        principalTable: "Acreedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuentasBuro_ConsultasBuro_ConsultaBuroId",
                        column: x => x.ConsultaBuroId,
                        principalTable: "ConsultasBuro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CuentasBuro_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuentasBuro_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuentasBuro_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BandasRiesgo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModeloScoringId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PorcentajeDesde = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    PorcentajeHasta = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    Decision = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BandasRiesgo", x => x.Id);
                    table.CheckConstraint("CK_BandasRiesgo_Decision", "[Decision] BETWEEN 1 AND 3");
                    table.CheckConstraint("CK_BandasRiesgo_Rango", "[PorcentajeDesde] < [PorcentajeHasta]");
                    table.ForeignKey(
                        name: "FK_BandasRiesgo_ModelosScoring_ModeloScoringId",
                        column: x => x.ModeloScoringId,
                        principalTable: "ModelosScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GruposIndicador",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModeloScoringId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Letra = table.Column<string>(type: "char(1)", nullable: false),
                    PuntajeMaximo = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GruposIndicador", x => x.Id);
                    table.CheckConstraint("CK_GruposIndicador_Letra", "[Letra] IN ('A','B','C','D')");
                    table.CheckConstraint("CK_GruposIndicador_PuntajeMaximo", "[PuntajeMaximo] > 0");
                    table.ForeignKey(
                        name: "FK_GruposIndicador_ModelosScoring_ModeloScoringId",
                        column: x => x.ModeloScoringId,
                        principalTable: "ModelosScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CapacidadPago",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CondicionCreditoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoliticaCreditoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DestinoCreditoId = table.Column<int>(type: "int", nullable: false),
                    IngresoGrupo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GastosDeclarados = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CargaInterna = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CargaExterna = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    Reintegro = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CapacidadBase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FactorDestinoAplicado = table.Column<decimal>(type: "decimal(9,4)", nullable: false, defaultValue: 1.0000m),
                    TopeRatio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TopeResidual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CuotaMaxima = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CuotaSolicitada = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PorcentajeEndeudamiento = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    BeneficioConsolidacion = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CabeEnCapacidad = table.Column<bool>(type: "bit", nullable: false),
                    FechaCalculo = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapacidadPago", x => x.Id);
                    table.CheckConstraint("CK_CapacidadPago_CabeEnCapacidad", "[CabeEnCapacidad] = CASE WHEN [CuotaSolicitada] <= [CuotaMaxima] THEN 1 ELSE 0 END");
                    table.CheckConstraint("CK_CapacidadPago_CuotaMaxima", "[CuotaMaxima] = CASE WHEN [TopeRatio] <= [TopeResidual] THEN [TopeRatio] ELSE [TopeResidual] END");
                    table.ForeignKey(
                        name: "FK_CapacidadPago_CondicionesCredito_CondicionCreditoId",
                        column: x => x.CondicionCreditoId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CapacidadPago_DestinosCredito_DestinoCreditoId",
                        column: x => x.DestinoCreditoId,
                        principalTable: "DestinosCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CapacidadPago_PoliticasCredito_PoliticaCreditoId",
                        column: x => x.PoliticaCreditoId,
                        principalTable: "PoliticasCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CapacidadPago_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CapacidadPago_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CapacidadPago_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComportamientoCuenta",
                columns: table => new
                {
                    CuentaBuroId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnioMes = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<byte>(type: "tinyint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComportamientoCuenta", x => new { x.CuentaBuroId, x.AnioMes });
                    table.CheckConstraint("CK_ComportamientoCuenta_Codigo", "[Codigo] IS NULL OR [Codigo] BETWEEN 0 AND 7");
                    table.ForeignKey(
                        name: "FK_ComportamientoCuenta_CuentasBuro_CuentaBuroId",
                        column: x => x.CuentaBuroId,
                        principalTable: "CuentasBuro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VariablesScoring",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModeloScoringId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GrupoIndicadorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrigenDatoId = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PuntajeMaximo = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    TipoResolucion = table.Column<int>(type: "int", nullable: false),
                    TipoDato = table.Column<int>(type: "int", nullable: false),
                    UnidadNatural = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ReglaAplicabilidad = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    PermiteSobrescritura = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Orden = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariablesScoring", x => x.Id);
                    table.CheckConstraint("CK_VariablesScoring_PuntajeMaximo", "[PuntajeMaximo] > 0");
                    table.CheckConstraint("CK_VariablesScoring_ReglaAplicabilidad", "[ReglaAplicabilidad] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_VariablesScoring_TipoDato", "[TipoDato] BETWEEN 1 AND 2");
                    table.CheckConstraint("CK_VariablesScoring_TipoResolucion", "[TipoResolucion] BETWEEN 1 AND 2");
                    table.ForeignKey(
                        name: "FK_VariablesScoring_GruposIndicador_GrupoIndicadorId",
                        column: x => x.GrupoIndicadorId,
                        principalTable: "GruposIndicador",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariablesScoring_ModelosScoring_ModeloScoringId",
                        column: x => x.ModeloScoringId,
                        principalTable: "ModelosScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VariablesScoring_OrigenesDato_OrigenDatoId",
                        column: x => x.OrigenDatoId,
                        principalTable: "OrigenesDato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeudasConsolidadas",
                columns: table => new
                {
                    CapacidadPagoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuentaBuroId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuotaCancelada = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BalanceCancelado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EvidenciaDocumentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeudasConsolidadas", x => new { x.CapacidadPagoId, x.CuentaBuroId });
                    table.ForeignKey(
                        name: "FK_DeudasConsolidadas_CapacidadPago_CapacidadPagoId",
                        column: x => x.CapacidadPagoId,
                        principalTable: "CapacidadPago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeudasConsolidadas_CuentasBuro_CuentaBuroId",
                        column: x => x.CuentaBuroId,
                        principalTable: "CuentasBuro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeudasConsolidadas_Documentos_EvidenciaDocumentoId",
                        column: x => x.EvidenciaDocumentoId,
                        principalTable: "Documentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Evaluaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroEvaluacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModeloScoringId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoliticaCreditoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CapacidadPagoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConsultaBuroId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BandaRiesgoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    PuntajeObtenido = table.Column<decimal>(type: "decimal(9,2)", nullable: false, defaultValue: 0m),
                    MaximoAplicable = table.Column<decimal>(type: "decimal(9,2)", nullable: false, defaultValue: 0m),
                    Porcentaje = table.Column<decimal>(type: "decimal(9,4)", nullable: false, defaultValue: 0m),
                    VariablesResueltas = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    VariablesAplicables = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Aprobado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PermiteAprobacionAutomatica = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AnalistaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaApertura = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaCierre = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evaluaciones", x => x.Id);
                    table.CheckConstraint("CK_Evaluaciones_Estado", "[Estado] BETWEEN 1 AND 3");
                    table.CheckConstraint("CK_Evaluaciones_Porcentaje", "[Porcentaje] BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_Evaluaciones_BandasRiesgo_BandaRiesgoId",
                        column: x => x.BandaRiesgoId,
                        principalTable: "BandasRiesgo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_CapacidadPago_CapacidadPagoId",
                        column: x => x.CapacidadPagoId,
                        principalTable: "CapacidadPago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_ConsultasBuro_ConsultaBuroId",
                        column: x => x.ConsultaBuroId,
                        principalTable: "ConsultasBuro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_ModelosScoring_ModeloScoringId",
                        column: x => x.ModeloScoringId,
                        principalTable: "ModelosScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_PoliticasCredito_PoliticaCreditoId",
                        column: x => x.PoliticaCreditoId,
                        principalTable: "PoliticasCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_Usuarios_AnalistaId",
                        column: x => x.AnalistaId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Evaluaciones_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TramosScoring",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VariableScoringId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    LimiteInferior = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    LimiteSuperior = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    ValorCategorico = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Etiqueta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Puntaje = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TramosScoring", x => x.Id);
                    table.CheckConstraint("CK_TramosScoring_Puntaje", "[Puntaje] >= 0");
                    table.CheckConstraint("CK_TramosScoring_Rango", "[Tipo] = 2 OR [LimiteSuperior] IS NULL OR [LimiteInferior] < [LimiteSuperior]");
                    table.CheckConstraint("CK_TramosScoring_Tipo", "[Tipo] BETWEEN 1 AND 2");
                    table.ForeignKey(
                        name: "FK_TramosScoring_VariablesScoring_VariableScoringId",
                        column: x => x.VariableScoringId,
                        principalTable: "VariablesScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DetallesEvaluacion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EvaluacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VariableScoringId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TramoScoringId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EstadoResolucion = table.Column<int>(type: "int", nullable: false),
                    ValorCrudo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ValorFormateado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EtiquetaTramo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PuntajeObtenido = table.Column<decimal>(type: "decimal(9,2)", nullable: false, defaultValue: 0m),
                    PuntajeMaximo = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    MotivoNoAplica = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    JustificacionCalculo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FueSobrescrito = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EsManual = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesEvaluacion", x => x.Id);
                    table.CheckConstraint("CK_DetallesEvaluacion_Estado", "[EstadoResolucion] BETWEEN 1 AND 4");
                    table.CheckConstraint("CK_DetallesEvaluacion_NoAplicaSinPuntaje", "[EstadoResolucion] <> 3 OR [PuntajeObtenido] = 0");
                    table.ForeignKey(
                        name: "FK_DetallesEvaluacion_Evaluaciones_EvaluacionId",
                        column: x => x.EvaluacionId,
                        principalTable: "Evaluaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetallesEvaluacion_TramosScoring_TramoScoringId",
                        column: x => x.TramoScoringId,
                        principalTable: "TramosScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesEvaluacion_VariablesScoring_VariableScoringId",
                        column: x => x.VariableScoringId,
                        principalTable: "VariablesScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SobrescriturasEvaluacion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DetalleEvaluacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TramoOriginalId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TramoAsignadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PuntajeOriginal = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    PuntajeAsignado = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Justificacion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FechaSobrescritura = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SobrescriturasEvaluacion", x => x.Id);
                    table.CheckConstraint("CK_Sobrescrituras_Justificacion", "LEN(LTRIM(RTRIM([Justificacion]))) > 0");
                    table.ForeignKey(
                        name: "FK_SobrescriturasEvaluacion_DetallesEvaluacion_DetalleEvaluacionId",
                        column: x => x.DetalleEvaluacionId,
                        principalTable: "DetallesEvaluacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SobrescriturasEvaluacion_TramosScoring_TramoAsignadoId",
                        column: x => x.TramoAsignadoId,
                        principalTable: "TramosScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SobrescriturasEvaluacion_TramosScoring_TramoOriginalId",
                        column: x => x.TramoOriginalId,
                        principalTable: "TramosScoring",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SobrescriturasEvaluacion_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BandasRiesgo_ModeloScoringId",
                table: "BandasRiesgo",
                column: "ModeloScoringId");

            migrationBuilder.CreateIndex(
                name: "IX_CapacidadPago_CondicionCreditoId",
                table: "CapacidadPago",
                column: "CondicionCreditoId");

            migrationBuilder.CreateIndex(
                name: "IX_CapacidadPago_DestinoCreditoId",
                table: "CapacidadPago",
                column: "DestinoCreditoId");

            migrationBuilder.CreateIndex(
                name: "IX_CapacidadPago_FechaCalculo",
                table: "CapacidadPago",
                column: "FechaCalculo");

            migrationBuilder.CreateIndex(
                name: "IX_CapacidadPago_PoliticaCreditoId",
                table: "CapacidadPago",
                column: "PoliticaCreditoId");

            migrationBuilder.CreateIndex(
                name: "IX_CapacidadPago_SolicitudId",
                table: "CapacidadPago",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_CapacidadPago_UsuarioCreacionId",
                table: "CapacidadPago",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_CapacidadPago_UsuarioModificacionId",
                table: "CapacidadPago",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_ClienteId",
                table: "ConsultasBuro",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_ConsentimientoId",
                table: "ConsultasBuro",
                column: "ConsentimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_FechaConsulta",
                table: "ConsultasBuro",
                column: "FechaConsulta");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_MonedaLocalId",
                table: "ConsultasBuro",
                column: "MonedaLocalId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_Proveedor",
                table: "ConsultasBuro",
                column: "Proveedor");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_SolicitudId",
                table: "ConsultasBuro",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_UsuarioCreacionId",
                table: "ConsultasBuro",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasBuro_UsuarioModificacionId",
                table: "ConsultasBuro",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_AcreedorId",
                table: "CuentasBuro",
                column: "AcreedorId");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_ConsultaBuroId",
                table: "CuentasBuro",
                column: "ConsultaBuroId");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_Estatus",
                table: "CuentasBuro",
                column: "Estatus");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_FechaApertura",
                table: "CuentasBuro",
                column: "FechaApertura");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_MonedaId",
                table: "CuentasBuro",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_TipoProducto",
                table: "CuentasBuro",
                column: "TipoProducto");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_UsuarioCreacionId",
                table: "CuentasBuro",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBuro_UsuarioModificacionId",
                table: "CuentasBuro",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesEvaluacion_EvaluacionId",
                table: "DetallesEvaluacion",
                column: "EvaluacionId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesEvaluacion_EvaluacionId_VariableScoringId",
                table: "DetallesEvaluacion",
                columns: new[] { "EvaluacionId", "VariableScoringId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetallesEvaluacion_FueSobrescrito",
                table: "DetallesEvaluacion",
                column: "FueSobrescrito");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesEvaluacion_TramoScoringId",
                table: "DetallesEvaluacion",
                column: "TramoScoringId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesEvaluacion_VariableScoringId",
                table: "DetallesEvaluacion",
                column: "VariableScoringId");

            migrationBuilder.CreateIndex(
                name: "IX_DeudasConsolidadas_CuentaBuroId",
                table: "DeudasConsolidadas",
                column: "CuentaBuroId");

            migrationBuilder.CreateIndex(
                name: "IX_DeudasConsolidadas_EvidenciaDocumentoId",
                table: "DeudasConsolidadas",
                column: "EvidenciaDocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_AnalistaId",
                table: "Evaluaciones",
                column: "AnalistaId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_BandaRiesgoId",
                table: "Evaluaciones",
                column: "BandaRiesgoId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_CapacidadPagoId",
                table: "Evaluaciones",
                column: "CapacidadPagoId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_ConsultaBuroId",
                table: "Evaluaciones",
                column: "ConsultaBuroId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_Estado",
                table: "Evaluaciones",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_FechaApertura",
                table: "Evaluaciones",
                column: "FechaApertura");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_ModeloScoringId",
                table: "Evaluaciones",
                column: "ModeloScoringId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_NumeroEvaluacion",
                table: "Evaluaciones",
                column: "NumeroEvaluacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_PoliticaCreditoId",
                table: "Evaluaciones",
                column: "PoliticaCreditoId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_Porcentaje",
                table: "Evaluaciones",
                column: "Porcentaje");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_SolicitudId",
                table: "Evaluaciones",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_UsuarioCreacionId",
                table: "Evaluaciones",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_UsuarioModificacionId",
                table: "Evaluaciones",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_GruposIndicador_ModeloScoringId",
                table: "GruposIndicador",
                column: "ModeloScoringId");

            migrationBuilder.CreateIndex(
                name: "IX_GruposIndicador_ModeloScoringId_Letra",
                table: "GruposIndicador",
                columns: new[] { "ModeloScoringId", "Letra" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModelosScoring_NumeroVersion",
                table: "ModelosScoring",
                column: "NumeroVersion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModelosScoring_UsuarioCreacionId",
                table: "ModelosScoring",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ModelosScoring_UsuarioModificacionId",
                table: "ModelosScoring",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "UQ_ModelosScoring_EsVigente",
                table: "ModelosScoring",
                column: "EsVigente",
                unique: true,
                filter: "[EsVigente] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_PoliticasCredito_FechaVigenciaDesde",
                table: "PoliticasCredito",
                column: "FechaVigenciaDesde");

            migrationBuilder.CreateIndex(
                name: "IX_PoliticasCredito_NumeroVersion",
                table: "PoliticasCredito",
                column: "NumeroVersion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PoliticasCredito_UsuarioCreacionId",
                table: "PoliticasCredito",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PoliticasCredito_UsuarioModificacionId",
                table: "PoliticasCredito",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "UQ_PoliticasCredito_EsVigente",
                table: "PoliticasCredito",
                column: "EsVigente",
                unique: true,
                filter: "[EsVigente] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_SobrescriturasEvaluacion_DetalleEvaluacionId",
                table: "SobrescriturasEvaluacion",
                column: "DetalleEvaluacionId");

            migrationBuilder.CreateIndex(
                name: "IX_SobrescriturasEvaluacion_FechaSobrescritura",
                table: "SobrescriturasEvaluacion",
                column: "FechaSobrescritura");

            migrationBuilder.CreateIndex(
                name: "IX_SobrescriturasEvaluacion_TramoAsignadoId",
                table: "SobrescriturasEvaluacion",
                column: "TramoAsignadoId");

            migrationBuilder.CreateIndex(
                name: "IX_SobrescriturasEvaluacion_TramoOriginalId",
                table: "SobrescriturasEvaluacion",
                column: "TramoOriginalId");

            migrationBuilder.CreateIndex(
                name: "IX_SobrescriturasEvaluacion_UsuarioId",
                table: "SobrescriturasEvaluacion",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TramosScoring_VariableScoringId",
                table: "TramosScoring",
                column: "VariableScoringId");

            migrationBuilder.CreateIndex(
                name: "IX_VariablesScoring_Activa",
                table: "VariablesScoring",
                column: "Activa");

            migrationBuilder.CreateIndex(
                name: "IX_VariablesScoring_GrupoIndicadorId",
                table: "VariablesScoring",
                column: "GrupoIndicadorId");

            migrationBuilder.CreateIndex(
                name: "IX_VariablesScoring_ModeloScoringId",
                table: "VariablesScoring",
                column: "ModeloScoringId");

            migrationBuilder.CreateIndex(
                name: "IX_VariablesScoring_ModeloScoringId_Codigo",
                table: "VariablesScoring",
                columns: new[] { "ModeloScoringId", "Codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VariablesScoring_OrigenDatoId",
                table: "VariablesScoring",
                column: "OrigenDatoId");

            // Invariante estructural Reintegro ⊆ CargaActual (§4.4 del plan):
            // DeudasConsolidadas sólo puede marcar cuentas que pertenezcan a la
            // consulta de buró VIGENTE de la MISMA solicitud que originó el
            // CapacidadPago. No es expresable como CHECK de fila (cruza tres
            // tablas), así que se impone con un trigger — es la única regla del
            // esquema que lo necesita.
            migrationBuilder.Sql(@"
CREATE TRIGGER dbo.TR_DeudasConsolidadas_ValidarConsulta
ON dbo.DeudasConsolidadas
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.CapacidadPago cp ON cp.Id = i.CapacidadPagoId
        JOIN dbo.CuentasBuro cb ON cb.Id = i.CuentaBuroId
        JOIN dbo.ConsultasBuro consulta ON consulta.Id = cb.ConsultaBuroId
        WHERE consulta.SolicitudId <> cp.SolicitudId
    )
    BEGIN
        RAISERROR ('DeudasConsolidadas: la cuenta del buro debe pertenecer a la consulta de la misma solicitud.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER dbo.TR_DeudasConsolidadas_ValidarConsulta;");

            migrationBuilder.DropTable(
                name: "ComportamientoCuenta");

            migrationBuilder.DropTable(
                name: "DeudasConsolidadas");

            migrationBuilder.DropTable(
                name: "SobrescriturasEvaluacion");

            migrationBuilder.DropTable(
                name: "CuentasBuro");

            migrationBuilder.DropTable(
                name: "DetallesEvaluacion");

            migrationBuilder.DropTable(
                name: "Evaluaciones");

            migrationBuilder.DropTable(
                name: "TramosScoring");

            migrationBuilder.DropTable(
                name: "BandasRiesgo");

            migrationBuilder.DropTable(
                name: "CapacidadPago");

            migrationBuilder.DropTable(
                name: "ConsultasBuro");

            migrationBuilder.DropTable(
                name: "VariablesScoring");

            migrationBuilder.DropTable(
                name: "PoliticasCredito");

            migrationBuilder.DropTable(
                name: "GruposIndicador");

            migrationBuilder.DropTable(
                name: "ModelosScoring");
        }
    }
}
