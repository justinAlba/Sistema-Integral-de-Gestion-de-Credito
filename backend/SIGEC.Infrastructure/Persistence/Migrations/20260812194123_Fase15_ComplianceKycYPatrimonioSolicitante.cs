using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase15_ComplianceKycYPatrimonioSolicitante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AdministraFondosPublicos",
                table: "Clientes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CategoriaRiesgoId",
                table: "Clientes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EnListaSospechosos",
                table: "Clientes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsGubernamental",
                table: "Clientes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsPep",
                table: "Clientes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaFinExposicionPep",
                table: "Clientes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaInicioExposicionPep",
                table: "Clientes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaMarcadoSospechoso",
                table: "Clientes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaRetiro",
                table: "Clientes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LimiteCredito",
                table: "Clientes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotaSospechoso",
                table: "Clientes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rnc",
                table: "Clientes",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoPep",
                table: "Clientes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioMarcadoSospechosoId",
                table: "Clientes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeCubierto",
                table: "ClasificacionesPrestamo",
                type: "decimal(9,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ActivoEfectivo",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ActivoInmueble",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ActivoMueble",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "GastoVivienda",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PasivoHipotecario",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PasivoObligatorio",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PasivoOtro",
                table: "ActividadesEconomicas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TipoViviendaId",
                table: "ActividadesEconomicas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CategoriasRiesgoCliente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Orden = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasRiesgoCliente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposVivienda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Orden = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposVivienda", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CategoriasRiesgoCliente",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "Orden" },
                values: new object[,]
                {
                    { 1, true, "BAJO", "Bajo", 1 },
                    { 2, true, "MEDIO", "Medio", 2 },
                    { 3, true, "ALTO", "Alto", 3 }
                });

            migrationBuilder.UpdateData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 1,
                column: "PorcentajeCubierto",
                value: null);

            migrationBuilder.UpdateData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 2,
                column: "PorcentajeCubierto",
                value: null);

            migrationBuilder.UpdateData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 3,
                column: "PorcentajeCubierto",
                value: null);

            migrationBuilder.UpdateData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 4,
                column: "PorcentajeCubierto",
                value: null);

            migrationBuilder.UpdateData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 5,
                column: "PorcentajeCubierto",
                value: null);

            migrationBuilder.InsertData(
                table: "TiposVivienda",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "Orden" },
                values: new object[,]
                {
                    { 1, true, "PROPIA", "Propia", 1 },
                    { 2, true, "FAMILIAR", "Familiar", 2 },
                    { 3, true, "ALQUILADA", "Alquilada", 3 },
                    { 4, true, "OTRA", "Otra", 4 }
                });

            migrationBuilder.InsertData(
                table: "VariablesScoring",
                columns: new[] { "Id", "Activa", "Codigo", "Descripcion", "GrupoIndicadorId", "ModeloScoringId", "Nombre", "Orden", "OrigenDatoId", "PuntajeMaximo", "ReglaAplicabilidad", "TipoDato", "TipoResolucion", "UnidadNatural" },
                values: new object[,]
                {
                    { new Guid("22000000-0000-0000-0000-00000000000f"), false, "PATRIMONIO_NETO", "(Efectivo + muebles + inmuebles) − (pasivos) declarado en el expediente. Foto de stock, complementa a EXCEDENTE_INGRESOS_GASTOS que mide flujo. Candidata inactiva — activar y calibrar tramos antes de usar.", new Guid("21000000-0000-0000-0000-00000000000a"), new Guid("20000000-0000-0000-0000-000000000001"), "Patrimonio neto declarado", 4, 1, 5m, 1, 1, 1, "RD$ patrimonio neto" },
                    { new Guid("22000000-0000-0000-0000-000000000010"), false, "ANTIGUEDAD_SOCIO", "Meses desde Cliente.FechaRegistro. Lealtad/antigüedad interna — distinta de MESES_EXPERIENCIA_CREDITICIA, que es antigüedad en el buró externo. Candidata inactiva — activar y calibrar tramos antes de usar.", new Guid("21000000-0000-0000-0000-00000000000c"), new Guid("20000000-0000-0000-0000-000000000001"), "Antigüedad como socio", 4, 1, 3m, 1, 1, 1, "meses" },
                    { new Guid("22000000-0000-0000-0000-000000000011"), false, "TIPO_VIVIENDA", "Propia/familiar/alquilada, declarado en el expediente. Estabilidad residencial, complementa a SITUACION_LABORAL. Candidata inactiva — activar y calibrar tramos antes de usar.", new Guid("21000000-0000-0000-0000-00000000000c"), new Guid("20000000-0000-0000-0000-000000000001"), "Tipo de vivienda", 5, 1, 2m, 1, 2, 1, "tipo de vivienda" }
                });

            migrationBuilder.InsertData(
                table: "TramosScoring",
                columns: new[] { "Id", "Etiqueta", "LimiteInferior", "LimiteSuperior", "Orden", "Puntaje", "Tipo", "ValorCategorico", "VariableScoringId" },
                values: new object[,]
                {
                    { new Guid("23000000-0000-0000-0000-000000000040"), "Patrimonio negativo", -1000000000m, 0m, 1, 0m, 1, null, new Guid("22000000-0000-0000-0000-00000000000f") },
                    { new Guid("23000000-0000-0000-0000-000000000041"), "Bajo", 0m, 50000m, 2, 1m, 1, null, new Guid("22000000-0000-0000-0000-00000000000f") },
                    { new Guid("23000000-0000-0000-0000-000000000042"), "Moderado", 50000m, 200000m, 3, 3m, 1, null, new Guid("22000000-0000-0000-0000-00000000000f") },
                    { new Guid("23000000-0000-0000-0000-000000000043"), "Alto", 200000m, null, 4, 5m, 1, null, new Guid("22000000-0000-0000-0000-00000000000f") },
                    { new Guid("23000000-0000-0000-0000-000000000044"), "Menos de 1 año", 0m, 12m, 1, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000010") },
                    { new Guid("23000000-0000-0000-0000-000000000045"), "1 a 3 años", 12m, 36m, 2, 1m, 1, null, new Guid("22000000-0000-0000-0000-000000000010") },
                    { new Guid("23000000-0000-0000-0000-000000000046"), "3 a 7 años", 36m, 84m, 3, 2m, 1, null, new Guid("22000000-0000-0000-0000-000000000010") },
                    { new Guid("23000000-0000-0000-0000-000000000047"), "7 años o más", 84m, null, 4, 3m, 1, null, new Guid("22000000-0000-0000-0000-000000000010") },
                    { new Guid("23000000-0000-0000-0000-000000000048"), "Vivienda propia", null, null, 1, 2m, 2, "PROPIA", new Guid("22000000-0000-0000-0000-000000000011") },
                    { new Guid("23000000-0000-0000-0000-000000000049"), "Vivienda familiar", null, null, 2, 1m, 2, "FAMILIAR", new Guid("22000000-0000-0000-0000-000000000011") },
                    { new Guid("23000000-0000-0000-0000-00000000004a"), "Vivienda alquilada", null, null, 3, 0m, 2, "ALQUILADA", new Guid("22000000-0000-0000-0000-000000000011") },
                    { new Guid("23000000-0000-0000-0000-00000000004b"), "Otra", null, null, 4, 0m, 2, "OTRA", new Guid("22000000-0000-0000-0000-000000000011") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CategoriaRiesgoId",
                table: "Clientes",
                column: "CategoriaRiesgoId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_EnListaSospechosos",
                table: "Clientes",
                column: "EnListaSospechosos");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_EsPep",
                table: "Clientes",
                column: "EsPep");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Rnc",
                table: "Clientes",
                column: "Rnc");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_UsuarioMarcadoSospechosoId",
                table: "Clientes",
                column: "UsuarioMarcadoSospechosoId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_LimiteCredito",
                table: "Clientes",
                sql: "[LimiteCredito] IS NULL OR [LimiteCredito] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_TipoPep",
                table: "Clientes",
                sql: "[TipoPep] IS NULL OR [TipoPep] BETWEEN 1 AND 4");

            migrationBuilder.CreateIndex(
                name: "IX_ActividadesEconomicas_TipoViviendaId",
                table: "ActividadesEconomicas",
                column: "TipoViviendaId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ActividadesEconomicas_Patrimonio",
                table: "ActividadesEconomicas",
                sql: "[ActivoEfectivo] >= 0 AND [ActivoMueble] >= 0 AND [ActivoInmueble] >= 0 AND [PasivoObligatorio] >= 0 AND [PasivoHipotecario] >= 0 AND [PasivoOtro] >= 0 AND [GastoVivienda] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasRiesgoCliente_Codigo",
                table: "CategoriasRiesgoCliente",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposVivienda_Codigo",
                table: "TiposVivienda",
                column: "Codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ActividadesEconomicas_TiposVivienda_TipoViviendaId",
                table: "ActividadesEconomicas",
                column: "TipoViviendaId",
                principalTable: "TiposVivienda",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_CategoriasRiesgoCliente_CategoriaRiesgoId",
                table: "Clientes",
                column: "CategoriaRiesgoId",
                principalTable: "CategoriasRiesgoCliente",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Usuarios_UsuarioMarcadoSospechosoId",
                table: "Clientes",
                column: "UsuarioMarcadoSospechosoId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActividadesEconomicas_TiposVivienda_TipoViviendaId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_CategoriasRiesgoCliente_CategoriaRiesgoId",
                table: "Clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Usuarios_UsuarioMarcadoSospechosoId",
                table: "Clientes");

            migrationBuilder.DropTable(
                name: "CategoriasRiesgoCliente");

            migrationBuilder.DropTable(
                name: "TiposVivienda");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_CategoriaRiesgoId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_EnListaSospechosos",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_EsPep",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_Rnc",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_UsuarioMarcadoSospechosoId",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_LimiteCredito",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_TipoPep",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_ActividadesEconomicas_TipoViviendaId",
                table: "ActividadesEconomicas");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ActividadesEconomicas_Patrimonio",
                table: "ActividadesEconomicas");

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000040"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000041"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000042"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000043"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000044"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000045"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000046"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000047"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000048"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000049"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000004a"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000004b"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-00000000000f"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000011"));

            migrationBuilder.DropColumn(
                name: "AdministraFondosPublicos",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "CategoriaRiesgoId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "EnListaSospechosos",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "EsGubernamental",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "EsPep",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "FechaFinExposicionPep",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "FechaInicioExposicionPep",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "FechaMarcadoSospechoso",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "FechaRetiro",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "LimiteCredito",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "NotaSospechoso",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Rnc",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "TipoPep",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "UsuarioMarcadoSospechosoId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "PorcentajeCubierto",
                table: "ClasificacionesPrestamo");

            migrationBuilder.DropColumn(
                name: "ActivoEfectivo",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "ActivoInmueble",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "ActivoMueble",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "GastoVivienda",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "PasivoHipotecario",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "PasivoObligatorio",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "PasivoOtro",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "TipoViviendaId",
                table: "ActividadesEconomicas");
        }
    }
}
