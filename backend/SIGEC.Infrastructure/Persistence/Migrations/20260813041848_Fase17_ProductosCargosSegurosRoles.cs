using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase17_ProductosCargosSegurosRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TasaMoratoriaDefecto",
                table: "TiposProducto",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ConfiguracionCargoSeguroId",
                table: "Seguros",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CargoTotal",
                table: "Cuotas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "EmpresasProveedoras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rnc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TipoEmpresa = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpresasProveedoras", x => x.Id);
                    table.CheckConstraint("CK_EmpresasProveedoras_TipoEmpresa", "[TipoEmpresa] BETWEEN 1 AND 3");
                });

            migrationBuilder.CreateTable(
                name: "TiposCargoSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EsSeguro = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposCargoSeguro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracionesCargoSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoCargoSeguroId = table.Column<int>(type: "int", nullable: false),
                    EmpresaProveedoraId = table.Column<int>(type: "int", nullable: false),
                    Porcentaje = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionesCargoSeguro", x => x.Id);
                    table.CheckConstraint("CK_ConfiguracionesCargoSeguro_Porcentaje", "[Porcentaje] >= 0 AND [Porcentaje] <= 100");
                    table.ForeignKey(
                        name: "FK_ConfiguracionesCargoSeguro_EmpresasProveedoras_EmpresaProveedoraId",
                        column: x => x.EmpresaProveedoraId,
                        principalTable: "EmpresasProveedoras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConfiguracionesCargoSeguro_TiposCargoSeguro_TipoCargoSeguroId",
                        column: x => x.TipoCargoSeguroId,
                        principalTable: "TiposCargoSeguro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cargos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CondicionCreditoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MontoMensual = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    ConfiguracionCargoSeguroId = table.Column<int>(type: "int", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cargos_CondicionesCredito_CondicionCreditoId",
                        column: x => x.CondicionCreditoId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cargos_ConfiguracionesCargoSeguro_ConfiguracionCargoSeguroId",
                        column: x => x.ConfiguracionCargoSeguroId,
                        principalTable: "ConfiguracionesCargoSeguro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cargos_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductosCargoSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoProductoId = table.Column<int>(type: "int", nullable: false),
                    ConfiguracionCargoSeguroId = table.Column<int>(type: "int", nullable: false),
                    Obligatorio = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductosCargoSeguro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductosCargoSeguro_ConfiguracionesCargoSeguro_ConfiguracionCargoSeguroId",
                        column: x => x.ConfiguracionCargoSeguroId,
                        principalTable: "ConfiguracionesCargoSeguro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductosCargoSeguro_TiposProducto_TipoProductoId",
                        column: x => x.TipoProductoId,
                        principalTable: "TiposProducto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EmpresasProveedoras",
                columns: new[] { "Id", "Activo", "FechaCreacion", "Nombre", "Rnc", "TipoEmpresa" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Seguros Universal, S.A.", null, 1 },
                    { 2, true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "La Colonial de Seguros, S.A.", null, 1 },
                    { 3, true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Seguros Reservas, S.A.", null, 1 },
                    { 4, true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Notaría interna — gastos legales", null, 2 },
                    { 5, true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Institución propia — cargos administrativos", null, 3 }
                });

            migrationBuilder.InsertData(
                table: "Permisos",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Modulo", "Nombre" },
                values: new object[,]
                {
                    { 12, true, "Producto.Administrar", null, "Producto", "Administrar productos de crédito" },
                    { 13, true, "CargoSeguro.Administrar", null, "CargoSeguro", "Administrar mantenimiento de cargos y seguros" },
                    { 14, true, "Cobranza.Ver", null, "Cobranza", "Ver cola de cobranza y préstamos" },
                    { 15, true, "Cobranza.RegistrarPago", null, "Cobranza", "Registrar pago de una cuota" },
                    { 16, true, "Cobranza.Gestionar", null, "Cobranza", "Gestionar cobranza (notas, promesas de pago)" },
                    { 17, true, "Renegociacion.Gestionar", null, "Renegociacion", "Gestionar renegociación de préstamos" },
                    { 18, true, "Reporteria.Ver", null, "Reporteria", "Ver reportería histórica" },
                    { 19, true, "Rol.Administrar", null, "Rol", "Dar de alta o inactivar roles" },
                    { 20, true, "Prestamo.Ver", null, "Prestamo", "Ver préstamos desembolsados" },
                    { 21, true, "Desembolso.Ejecutar", null, "Desembolso", "Ejecutar un desembolso ya autorizado" }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descripcion",
                value: "Configura catálogos, productos, cargos/seguros, modelo de scoring, roles y usuarios.");

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 6, true, "COBRADOR", "Gestiona la cola de mora, registra pagos y da seguimiento a promesas de pago.", "Gestor de cobranza" },
                    { 7, true, "CAJERO", "Ejecuta desembolsos ya autorizados; no decide sobre solicitudes.", "Cajero / Ejecutor de desembolso" }
                });

            migrationBuilder.InsertData(
                table: "TiposCargoSeguro",
                columns: new[] { "Id", "Activo", "Codigo", "EsSeguro", "FechaCreacion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "SEGURO_DESGRAVAMEN", true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Seguro de desgravamen (vida)" },
                    { 2, true, "SEGURO_INCENDIO", true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Seguro contra incendio (bien inmueble)" },
                    { 3, true, "SEGURO_VEHICULO", true, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Seguro del vehículo financiado" }
                });

            migrationBuilder.InsertData(
                table: "TiposCargoSeguro",
                columns: new[] { "Id", "Activo", "Codigo", "FechaCreacion", "Nombre" },
                values: new object[,]
                {
                    { 4, true, "COMISION_APERTURA", new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Comisión de apertura" },
                    { 5, true, "GASTOS_LEGALES", new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Gastos legales / notariales" },
                    { 6, true, "GASTOS_COBRANZA", new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Gastos administrativos de cobranza" }
                });

            migrationBuilder.UpdateData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 1,
                column: "TasaMoratoriaDefecto",
                value: 36.0m);

            migrationBuilder.UpdateData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 2,
                column: "TasaMoratoriaDefecto",
                value: 30.0m);

            migrationBuilder.UpdateData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 3,
                column: "TasaMoratoriaDefecto",
                value: 18.0m);

            migrationBuilder.UpdateData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 4,
                column: "TasaMoratoriaDefecto",
                value: 24.0m);

            migrationBuilder.InsertData(
                table: "ConfiguracionesCargoSeguro",
                columns: new[] { "Id", "Activo", "EmpresaProveedoraId", "FechaCreacion", "Porcentaje", "TipoCargoSeguroId" },
                values: new object[,]
                {
                    { 1, true, 1, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0.60m, 1 },
                    { 2, true, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0.55m, 1 },
                    { 3, true, 1, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0.30m, 2 },
                    { 4, true, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1.20m, 3 },
                    { 5, true, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1.00m, 4 },
                    { 6, true, 4, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0.50m, 5 },
                    { 7, true, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0.25m, 6 }
                });

            migrationBuilder.InsertData(
                table: "RolesPermisos",
                columns: new[] { "PermisoId", "RolId", "FechaAsignacion" },
                values: new object[,]
                {
                    { 17, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, 4, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, 6, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, 6, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, 6, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, 6, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, 7, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, 7, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Seguros_ConfiguracionCargoSeguroId",
                table: "Seguros",
                column: "ConfiguracionCargoSeguroId");

            migrationBuilder.CreateIndex(
                name: "IX_Cargos_CondicionCreditoId",
                table: "Cargos",
                column: "CondicionCreditoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cargos_ConfiguracionCargoSeguroId",
                table: "Cargos",
                column: "ConfiguracionCargoSeguroId");

            migrationBuilder.CreateIndex(
                name: "IX_Cargos_UsuarioCreacionId",
                table: "Cargos",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesCargoSeguro_EmpresaProveedoraId",
                table: "ConfiguracionesCargoSeguro",
                column: "EmpresaProveedoraId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesCargoSeguro_TipoCargoSeguroId_EmpresaProveedoraId",
                table: "ConfiguracionesCargoSeguro",
                columns: new[] { "TipoCargoSeguroId", "EmpresaProveedoraId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmpresasProveedoras_Nombre",
                table: "EmpresasProveedoras",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductosCargoSeguro_ConfiguracionCargoSeguroId",
                table: "ProductosCargoSeguro",
                column: "ConfiguracionCargoSeguroId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductosCargoSeguro_TipoProductoId_ConfiguracionCargoSeguroId",
                table: "ProductosCargoSeguro",
                columns: new[] { "TipoProductoId", "ConfiguracionCargoSeguroId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposCargoSeguro_Codigo",
                table: "TiposCargoSeguro",
                column: "Codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Seguros_ConfiguracionesCargoSeguro_ConfiguracionCargoSeguroId",
                table: "Seguros",
                column: "ConfiguracionCargoSeguroId",
                principalTable: "ConfiguracionesCargoSeguro",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Seguros_ConfiguracionesCargoSeguro_ConfiguracionCargoSeguroId",
                table: "Seguros");

            migrationBuilder.DropTable(
                name: "Cargos");

            migrationBuilder.DropTable(
                name: "ProductosCargoSeguro");

            migrationBuilder.DropTable(
                name: "ConfiguracionesCargoSeguro");

            migrationBuilder.DropTable(
                name: "EmpresasProveedoras");

            migrationBuilder.DropTable(
                name: "TiposCargoSeguro");

            migrationBuilder.DropIndex(
                name: "IX_Seguros_ConfiguracionCargoSeguroId",
                table: "Seguros");

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 17, 2 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 18, 2 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 14, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 18, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 20, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 21, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 18, 4 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 12, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 13, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 14, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 15, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 16, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 17, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 18, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 19, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 20, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 21, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 14, 6 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 15, 6 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 16, 6 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 20, 6 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 20, 7 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 21, 7 });

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "TasaMoratoriaDefecto",
                table: "TiposProducto");

            migrationBuilder.DropColumn(
                name: "ConfiguracionCargoSeguroId",
                table: "Seguros");

            migrationBuilder.DropColumn(
                name: "CargoTotal",
                table: "Cuotas");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descripcion",
                value: "Configura catálogos, modelo de scoring y usuarios.");
        }
    }
}
