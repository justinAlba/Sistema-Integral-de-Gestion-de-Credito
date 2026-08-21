using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase13_PoliticaCreditoConfigurable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RazonRechazoId",
                table: "Solicitudes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCambio",
                table: "PoliticasCredito",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RazonesRechazo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RazonesRechazo", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Permisos",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Modulo", "Nombre" },
                values: new object[] { 10, true, "Politica.Configurar", null, "Politica", "Configurar política de crédito" });

            migrationBuilder.UpdateData(
                table: "PoliticasCredito",
                keyColumn: "Id",
                keyValue: new Guid("25000000-0000-0000-0000-000000000001"),
                column: "MotivoCambio",
                value: null);

            migrationBuilder.InsertData(
                table: "RazonesRechazo",
                columns: new[] { "Id", "Activo", "FechaCreacion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Buró de crédito desfavorable" },
                    { 2, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Capacidad de pago insuficiente" },
                    { 3, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Documentación incompleta o inconsistente" },
                    { 4, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "No cumple política interna de crédito" },
                    { 5, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Referencias no verificables" },
                    { 6, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Desistimiento del socio" },
                    { 7, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Otro" }
                });

            migrationBuilder.InsertData(
                table: "RolesPermisos",
                columns: new[] { "PermisoId", "RolId", "FechaAsignacion" },
                values: new object[] { 10, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_RazonRechazoId",
                table: "Solicitudes",
                column: "RazonRechazoId");

            migrationBuilder.CreateIndex(
                name: "IX_RazonesRechazo_Nombre",
                table: "RazonesRechazo",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Solicitudes_RazonesRechazo_RazonRechazoId",
                table: "Solicitudes",
                column: "RazonRechazoId",
                principalTable: "RazonesRechazo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Solicitudes_RazonesRechazo_RazonRechazoId",
                table: "Solicitudes");

            migrationBuilder.DropTable(
                name: "RazonesRechazo");

            migrationBuilder.DropIndex(
                name: "IX_Solicitudes_RazonRechazoId",
                table: "Solicitudes");

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 10, 5 });

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "RazonRechazoId",
                table: "Solicitudes");

            migrationBuilder.DropColumn(
                name: "MotivoCambio",
                table: "PoliticasCredito");
        }
    }
}
