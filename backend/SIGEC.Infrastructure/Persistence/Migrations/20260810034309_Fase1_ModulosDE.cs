using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase1_ModulosDE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ActividadesEconomicas",
                table: "ActividadesEconomicas");

            migrationBuilder.DropIndex(
                name: "IX_ActividadesEconomicas_ClienteId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "ActividadEmpresa",
                table: "EmpresasParticipacion");

            migrationBuilder.DropColumn(
                name: "ConyugeApellidos",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "ConyugeDocumento",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "ConyugeNombres",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "ConyugeOcupacion",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "ConyugeTelefono",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Municipio",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Sector",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "CargoOcupacion",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "GastosMensualesEstimados",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "MontoAhorros",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "MontoRemesasMensual",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "NombreEmpresaEmpleador",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "OtrosIngresosMensuales",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "RecibeRemesas",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "TelefonoEmpleador",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "TiempoLaborandoMeses",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "TiempoNegocioMeses",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "TieneAhorros",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "TipoNegocio",
                table: "ActividadesEconomicas");

            migrationBuilder.RenameColumn(
                name: "SituacionLaboral",
                table: "ActividadesEconomicas",
                newName: "SituacionLaboralId");

            migrationBuilder.RenameColumn(
                name: "NombreNegocioPropio",
                table: "ActividadesEconomicas",
                newName: "Ocupacion");

            migrationBuilder.AlterColumn<decimal>(
                name: "PorcentajeParticipacion",
                table: "EmpresasParticipacion",
                type: "decimal(9,4)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NombreEmpresa",
                table: "EmpresasParticipacion",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "EmpresasParticipacion",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "EmpresasParticipacion",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioCreacionId",
                table: "EmpresasParticipacion",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioModificacionId",
                table: "EmpresasParticipacion",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaRegistro",
                table: "Clientes",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Clientes",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Clientes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectorId",
                table: "Clientes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioCreacionId",
                table: "Clientes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioModificacionId",
                table: "Clientes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "IngresoMensual",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(14,2)");

            migrationBuilder.AlterColumn<int>(
                name: "CantidadDependientes",
                table: "ActividadesEconomicas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "Ahorros",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "ActividadesEconomicas",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaIngresoEmpleo",
                table: "ActividadesEconomicas",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "ActividadesEconomicas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GastosMensuales",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "NombreEmpleador",
                table: "ActividadesEconomicas",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtrosIngresos",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Remesas",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioCreacionId",
                table: "ActividadesEconomicas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioModificacionId",
                table: "ActividadesEconomicas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActividadesEconomicas",
                table: "ActividadesEconomicas",
                column: "ClienteId");

            migrationBuilder.CreateTable(
                name: "Conyuges",
                columns: table => new
                {
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConyugeClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Nombres = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NumeroDocumento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Ocupacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IngresoMensual = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conyuges", x => x.ClienteId);
                    table.ForeignKey(
                        name: "FK_Conyuges_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Conyuges_Clientes_ConyugeClienteId",
                        column: x => x.ConyugeClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conyuges_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conyuges_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Solicitudes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroSolicitud = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoProductoId = table.Column<int>(type: "int", nullable: false),
                    DestinoCreditoId = table.Column<int>(type: "int", nullable: false),
                    ClasificacionPrestamoId = table.Column<int>(type: "int", nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    AnalistaAsignadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NotasAdicionales = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MotivoRechazo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaDecision = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioDecisionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Solicitudes", x => x.Id);
                    table.CheckConstraint("CK_Solicitudes_Estado", "[Estado] BETWEEN 1 AND 7");
                    table.CheckConstraint("CK_Solicitudes_MotivoRechazo", "[Estado] <> 6 OR [MotivoRechazo] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_Solicitudes_ClasificacionesPrestamo_ClasificacionPrestamoId",
                        column: x => x.ClasificacionPrestamoId,
                        principalTable: "ClasificacionesPrestamo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitudes_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitudes_DestinosCredito_DestinoCreditoId",
                        column: x => x.DestinoCreditoId,
                        principalTable: "DestinosCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitudes_TiposProducto_TipoProductoId",
                        column: x => x.TipoProductoId,
                        principalTable: "TiposProducto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitudes_Usuarios_AnalistaAsignadoId",
                        column: x => x.AnalistaAsignadoId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitudes_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitudes_Usuarios_UsuarioDecisionId",
                        column: x => x.UsuarioDecisionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitudes_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ValidacionesCedula",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NumeroCedula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DigitoVerificadorValido = table.Column<bool>(type: "bit", nullable: false),
                    ConsultaJceRealizada = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    VigenteEnJce = table.Column<bool>(type: "bit", nullable: true),
                    RespuestaCruda = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Proveedor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaConsulta = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValidacionesCedula", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ValidacionesCedula_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValidacionesCedula_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValidacionesCedula_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CondicionesCredito",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PlazoMeses = table.Column<int>(type: "int", nullable: false),
                    TasaAnual = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    TasaMoratoria = table.Column<decimal>(type: "decimal(9,4)", nullable: false, defaultValue: 0m),
                    MetodoAmortizacion = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Periodicidad = table.Column<int>(type: "int", nullable: false, defaultValue: 3),
                    MontoInicial = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    IncluyeSeguro = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ComisionPorcentaje = table.Column<decimal>(type: "decimal(9,4)", nullable: false, defaultValue: 0m),
                    DiasGracia = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    DiaPago = table.Column<int>(type: "int", nullable: true),
                    CuotaCalculada = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FechaInicioPrevista = table.Column<DateOnly>(type: "date", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CondicionesCredito", x => x.Id);
                    table.CheckConstraint("CK_CondicionesCredito_MetodoAmortizacion", "[MetodoAmortizacion] BETWEEN 1 AND 2");
                    table.CheckConstraint("CK_CondicionesCredito_Monto", "[Monto] > 0");
                    table.CheckConstraint("CK_CondicionesCredito_Periodicidad", "[Periodicidad] BETWEEN 1 AND 3");
                    table.CheckConstraint("CK_CondicionesCredito_Plazo", "[PlazoMeses] > 0");
                    table.CheckConstraint("CK_CondicionesCredito_Tasa", "[TasaAnual] BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_CondicionesCredito_Tipo", "[Tipo] BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_CondicionesCredito_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CondicionesCredito_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CondicionesCredito_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Documentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TipoDocumentoId = table.Column<int>(type: "int", nullable: false),
                    NombreArchivo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RutaAlmacenamiento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Requerido = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Adjuntado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaAdjunto = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documentos", x => x.Id);
                    table.CheckConstraint("CK_Documentos_AlMenosUnaReferencia", "[ClienteId] IS NOT NULL OR [SolicitudId] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_Documentos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_TiposDocumento_TipoDocumentoId",
                        column: x => x.TipoDocumentoId,
                        principalTable: "TiposDocumento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Garantias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrestamoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TipoGarantiaId = table.Column<int>(type: "int", nullable: false),
                    GrupoGarantiaId = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ValorTasado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaTasacion = table.Column<DateOnly>(type: "date", nullable: true),
                    FechaVencimientoTasacion = table.Column<DateOnly>(type: "date", nullable: true),
                    UbicacionOMatricula = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Garantias", x => x.Id);
                    table.CheckConstraint("CK_Garantias_Estado", "[Estado] BETWEEN 1 AND 3");
                    table.CheckConstraint("CK_Garantias_ValorTasado", "[ValorTasado] > 0");
                    table.ForeignKey(
                        name: "FK_Garantias_GruposGarantia_GrupoGarantiaId",
                        column: x => x.GrupoGarantiaId,
                        principalTable: "GruposGarantia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Garantias_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Garantias_TiposGarantia_TipoGarantiaId",
                        column: x => x.TipoGarantiaId,
                        principalTable: "TiposGarantia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Garantias_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Garantias_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RelacionadosSolicitud",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoRelacionadoId = table.Column<int>(type: "int", nullable: false),
                    EsTitular = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ComputaIngreso = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IngresoReconocido = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    JustificacionIngreso = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Orden = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelacionadosSolicitud", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RelacionadosSolicitud_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RelacionadosSolicitud_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RelacionadosSolicitud_TiposRelacionado_TipoRelacionadoId",
                        column: x => x.TipoRelacionadoId,
                        principalTable: "TiposRelacionado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RelacionadosSolicitud_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RelacionadosSolicitud_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Amortizaciones",
                columns: table => new
                {
                    CondicionCreditoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    FechaVencimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    Capital = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Interes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Seguro = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CuotaTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SaldoPendiente = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amortizaciones", x => new { x.CondicionCreditoId, x.Numero });
                    table.ForeignKey(
                        name: "FK_Amortizaciones_CondicionesCredito_CondicionCreditoId",
                        column: x => x.CondicionCreditoId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Seguros",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CondicionCreditoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoSeguro = table.Column<int>(type: "int", nullable: false),
                    Aseguradora = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    NumeroPoliza = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PrimaMensual = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    SumaAsegurada = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FechaVencimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seguros", x => x.Id);
                    table.CheckConstraint("CK_Seguros_TipoSeguro", "[TipoSeguro] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_Seguros_CondicionesCredito_CondicionCreditoId",
                        column: x => x.CondicionCreditoId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Seguros_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Seguros_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConsentimientosBuro",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Medio = table.Column<int>(type: "int", nullable: false),
                    Alcance = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FechaOtorgamiento = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaVencimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    DocumentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Revocado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsentimientosBuro", x => x.Id);
                    table.CheckConstraint("CK_ConsentimientosBuro_Medio", "[Medio] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_ConsentimientosBuro_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsentimientosBuro_Documentos_DocumentoId",
                        column: x => x.DocumentoId,
                        principalTable: "Documentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsentimientosBuro_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsentimientosBuro_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsentimientosBuro_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmpresasParticipacion_UsuarioCreacionId",
                table: "EmpresasParticipacion",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmpresasParticipacion_UsuarioModificacionId",
                table: "EmpresasParticipacion",
                column: "UsuarioModificacionId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EmpresasParticipacion_TipoRelacion",
                table: "EmpresasParticipacion",
                sql: "[TipoRelacion] BETWEEN 1 AND 4");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Apellidos",
                table: "Clientes",
                column: "Apellidos");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Estado",
                table: "Clientes",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_FechaRegistro",
                table: "Clientes",
                column: "FechaRegistro");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Nombres",
                table: "Clientes",
                column: "Nombres");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_SectorId",
                table: "Clientes",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_UsuarioCreacionId",
                table: "Clientes",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_UsuarioModificacionId",
                table: "Clientes",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ActividadesEconomicas_SituacionLaboralId",
                table: "ActividadesEconomicas",
                column: "SituacionLaboralId");

            migrationBuilder.CreateIndex(
                name: "IX_ActividadesEconomicas_UsuarioCreacionId",
                table: "ActividadesEconomicas",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ActividadesEconomicas_UsuarioModificacionId",
                table: "ActividadesEconomicas",
                column: "UsuarioModificacionId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ActividadesEconomicas_Montos",
                table: "ActividadesEconomicas",
                sql: "[IngresoMensual] >= 0 AND [OtrosIngresos] >= 0 AND [Remesas] >= 0 AND [GastosMensuales] >= 0 AND [Ahorros] >= 0 AND [CantidadDependientes] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_CondicionesCredito_SolicitudId",
                table: "CondicionesCredito",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_CondicionesCredito_Tipo",
                table: "CondicionesCredito",
                column: "Tipo");

            migrationBuilder.CreateIndex(
                name: "IX_CondicionesCredito_UsuarioCreacionId",
                table: "CondicionesCredito",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_CondicionesCredito_UsuarioModificacionId",
                table: "CondicionesCredito",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentimientosBuro_ClienteId",
                table: "ConsentimientosBuro",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentimientosBuro_DocumentoId",
                table: "ConsentimientosBuro",
                column: "DocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentimientosBuro_FechaOtorgamiento",
                table: "ConsentimientosBuro",
                column: "FechaOtorgamiento");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentimientosBuro_FechaVencimiento",
                table: "ConsentimientosBuro",
                column: "FechaVencimiento");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentimientosBuro_SolicitudId",
                table: "ConsentimientosBuro",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentimientosBuro_UsuarioCreacionId",
                table: "ConsentimientosBuro",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentimientosBuro_UsuarioModificacionId",
                table: "ConsentimientosBuro",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Conyuges_ConyugeClienteId",
                table: "Conyuges",
                column: "ConyugeClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Conyuges_NumeroDocumento",
                table: "Conyuges",
                column: "NumeroDocumento");

            migrationBuilder.CreateIndex(
                name: "IX_Conyuges_UsuarioCreacionId",
                table: "Conyuges",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Conyuges_UsuarioModificacionId",
                table: "Conyuges",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_Adjuntado",
                table: "Documentos",
                column: "Adjuntado");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_ClienteId",
                table: "Documentos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_SolicitudId",
                table: "Documentos",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_TipoDocumentoId",
                table: "Documentos",
                column: "TipoDocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_UsuarioCreacionId",
                table: "Documentos",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_UsuarioModificacionId",
                table: "Documentos",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_Estado",
                table: "Garantias",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_FechaVencimientoTasacion",
                table: "Garantias",
                column: "FechaVencimientoTasacion");

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_GrupoGarantiaId",
                table: "Garantias",
                column: "GrupoGarantiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_SolicitudId",
                table: "Garantias",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_TipoGarantiaId",
                table: "Garantias",
                column: "TipoGarantiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_UsuarioCreacionId",
                table: "Garantias",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_UsuarioModificacionId",
                table: "Garantias",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_RelacionadosSolicitud_ClienteId",
                table: "RelacionadosSolicitud",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_RelacionadosSolicitud_ComputaIngreso",
                table: "RelacionadosSolicitud",
                column: "ComputaIngreso");

            migrationBuilder.CreateIndex(
                name: "IX_RelacionadosSolicitud_TipoRelacionadoId",
                table: "RelacionadosSolicitud",
                column: "TipoRelacionadoId");

            migrationBuilder.CreateIndex(
                name: "IX_RelacionadosSolicitud_UsuarioCreacionId",
                table: "RelacionadosSolicitud",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_RelacionadosSolicitud_UsuarioModificacionId",
                table: "RelacionadosSolicitud",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "UQ_RelacionadosSolicitud_Titular",
                table: "RelacionadosSolicitud",
                column: "SolicitudId",
                unique: true,
                filter: "[EsTitular] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Seguros_CondicionCreditoId",
                table: "Seguros",
                column: "CondicionCreditoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Seguros_UsuarioCreacionId",
                table: "Seguros",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Seguros_UsuarioModificacionId",
                table: "Seguros",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_AnalistaAsignadoId",
                table: "Solicitudes",
                column: "AnalistaAsignadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_ClasificacionPrestamoId",
                table: "Solicitudes",
                column: "ClasificacionPrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_ClienteId",
                table: "Solicitudes",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_DestinoCreditoId",
                table: "Solicitudes",
                column: "DestinoCreditoId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_Estado",
                table: "Solicitudes",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_FechaSolicitud",
                table: "Solicitudes",
                column: "FechaSolicitud");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_NumeroSolicitud",
                table: "Solicitudes",
                column: "NumeroSolicitud",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_TipoProductoId",
                table: "Solicitudes",
                column: "TipoProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_UsuarioCreacionId",
                table: "Solicitudes",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_UsuarioDecisionId",
                table: "Solicitudes",
                column: "UsuarioDecisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_UsuarioModificacionId",
                table: "Solicitudes",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesCedula_ClienteId",
                table: "ValidacionesCedula",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesCedula_FechaConsulta",
                table: "ValidacionesCedula",
                column: "FechaConsulta");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesCedula_NumeroCedula",
                table: "ValidacionesCedula",
                column: "NumeroCedula");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesCedula_UsuarioCreacionId",
                table: "ValidacionesCedula",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesCedula_UsuarioModificacionId",
                table: "ValidacionesCedula",
                column: "UsuarioModificacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActividadesEconomicas_SituacionesLaborales_SituacionLaboralId",
                table: "ActividadesEconomicas",
                column: "SituacionLaboralId",
                principalTable: "SituacionesLaborales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActividadesEconomicas_Usuarios_UsuarioCreacionId",
                table: "ActividadesEconomicas",
                column: "UsuarioCreacionId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActividadesEconomicas_Usuarios_UsuarioModificacionId",
                table: "ActividadesEconomicas",
                column: "UsuarioModificacionId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Sectores_SectorId",
                table: "Clientes",
                column: "SectorId",
                principalTable: "Sectores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Usuarios_UsuarioCreacionId",
                table: "Clientes",
                column: "UsuarioCreacionId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Usuarios_UsuarioModificacionId",
                table: "Clientes",
                column: "UsuarioModificacionId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmpresasParticipacion_Usuarios_UsuarioCreacionId",
                table: "EmpresasParticipacion",
                column: "UsuarioCreacionId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmpresasParticipacion_Usuarios_UsuarioModificacionId",
                table: "EmpresasParticipacion",
                column: "UsuarioModificacionId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActividadesEconomicas_SituacionesLaborales_SituacionLaboralId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropForeignKey(
                name: "FK_ActividadesEconomicas_Usuarios_UsuarioCreacionId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropForeignKey(
                name: "FK_ActividadesEconomicas_Usuarios_UsuarioModificacionId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Sectores_SectorId",
                table: "Clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Usuarios_UsuarioCreacionId",
                table: "Clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Usuarios_UsuarioModificacionId",
                table: "Clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmpresasParticipacion_Usuarios_UsuarioCreacionId",
                table: "EmpresasParticipacion");

            migrationBuilder.DropForeignKey(
                name: "FK_EmpresasParticipacion_Usuarios_UsuarioModificacionId",
                table: "EmpresasParticipacion");

            migrationBuilder.DropTable(
                name: "Amortizaciones");

            migrationBuilder.DropTable(
                name: "ConsentimientosBuro");

            migrationBuilder.DropTable(
                name: "Conyuges");

            migrationBuilder.DropTable(
                name: "Garantias");

            migrationBuilder.DropTable(
                name: "RelacionadosSolicitud");

            migrationBuilder.DropTable(
                name: "Seguros");

            migrationBuilder.DropTable(
                name: "ValidacionesCedula");

            migrationBuilder.DropTable(
                name: "Documentos");

            migrationBuilder.DropTable(
                name: "CondicionesCredito");

            migrationBuilder.DropTable(
                name: "Solicitudes");

            migrationBuilder.DropIndex(
                name: "IX_EmpresasParticipacion_UsuarioCreacionId",
                table: "EmpresasParticipacion");

            migrationBuilder.DropIndex(
                name: "IX_EmpresasParticipacion_UsuarioModificacionId",
                table: "EmpresasParticipacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EmpresasParticipacion_TipoRelacion",
                table: "EmpresasParticipacion");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_Apellidos",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_Estado",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_FechaRegistro",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_Nombres",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_SectorId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_UsuarioCreacionId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_UsuarioModificacionId",
                table: "Clientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ActividadesEconomicas",
                table: "ActividadesEconomicas");

            migrationBuilder.DropIndex(
                name: "IX_ActividadesEconomicas_SituacionLaboralId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropIndex(
                name: "IX_ActividadesEconomicas_UsuarioCreacionId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropIndex(
                name: "IX_ActividadesEconomicas_UsuarioModificacionId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ActividadesEconomicas_Montos",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "EmpresasParticipacion");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "EmpresasParticipacion");

            migrationBuilder.DropColumn(
                name: "UsuarioCreacionId",
                table: "EmpresasParticipacion");

            migrationBuilder.DropColumn(
                name: "UsuarioModificacionId",
                table: "EmpresasParticipacion");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "UsuarioCreacionId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "UsuarioModificacionId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Ahorros",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "FechaIngresoEmpleo",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "GastosMensuales",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "NombreEmpleador",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "OtrosIngresos",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "Remesas",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "UsuarioCreacionId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "UsuarioModificacionId",
                table: "ActividadesEconomicas");

            migrationBuilder.RenameColumn(
                name: "SituacionLaboralId",
                table: "ActividadesEconomicas",
                newName: "SituacionLaboral");

            migrationBuilder.RenameColumn(
                name: "Ocupacion",
                table: "ActividadesEconomicas",
                newName: "NombreNegocioPropio");

            migrationBuilder.AlterColumn<decimal>(
                name: "PorcentajeParticipacion",
                table: "EmpresasParticipacion",
                type: "decimal(5,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,4)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NombreEmpresa",
                table: "EmpresasParticipacion",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "ActividadEmpresa",
                table: "EmpresasParticipacion",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaRegistro",
                table: "Clientes",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<string>(
                name: "ConyugeApellidos",
                table: "Clientes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConyugeDocumento",
                table: "Clientes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConyugeNombres",
                table: "Clientes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConyugeOcupacion",
                table: "Clientes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConyugeTelefono",
                table: "Clientes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Municipio",
                table: "Clientes",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Clientes",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Sector",
                table: "Clientes",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "IngresoMensual",
                table: "ActividadesEconomicas",
                type: "decimal(14,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "CantidadDependientes",
                table: "ActividadesEconomicas",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "ActividadesEconomicas",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "CargoOcupacion",
                table: "ActividadesEconomicas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GastosMensualesEstimados",
                table: "ActividadesEconomicas",
                type: "decimal(14,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoAhorros",
                table: "ActividadesEconomicas",
                type: "decimal(14,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoRemesasMensual",
                table: "ActividadesEconomicas",
                type: "decimal(14,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreEmpresaEmpleador",
                table: "ActividadesEconomicas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtrosIngresosMensuales",
                table: "ActividadesEconomicas",
                type: "decimal(14,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "RecibeRemesas",
                table: "ActividadesEconomicas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TelefonoEmpleador",
                table: "ActividadesEconomicas",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TiempoLaborandoMeses",
                table: "ActividadesEconomicas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TiempoNegocioMeses",
                table: "ActividadesEconomicas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TieneAhorros",
                table: "ActividadesEconomicas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TipoNegocio",
                table: "ActividadesEconomicas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActividadesEconomicas",
                table: "ActividadesEconomicas",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ActividadesEconomicas_ClienteId",
                table: "ActividadesEconomicas",
                column: "ClienteId",
                unique: true);
        }
    }
}
