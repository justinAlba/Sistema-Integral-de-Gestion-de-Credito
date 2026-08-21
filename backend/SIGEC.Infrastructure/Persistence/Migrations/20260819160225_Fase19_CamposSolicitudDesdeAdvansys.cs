using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase19_CamposSolicitudDesdeAdvansys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsReenganchado",
                table: "Prestamos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "PrestamoAnteriorId",
                table: "Prestamos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EsLineaCredito",
                table: "CondicionesCredito",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Flexibilizado",
                table: "CondicionesCredito",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsExterno",
                table: "Cargos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Porcentaje",
                table: "Cargos",
                type: "decimal(9,4)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_PrestamoAnteriorId",
                table: "Prestamos",
                column: "PrestamoAnteriorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamos_Prestamos_PrestamoAnteriorId",
                table: "Prestamos",
                column: "PrestamoAnteriorId",
                principalTable: "Prestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prestamos_Prestamos_PrestamoAnteriorId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_PrestamoAnteriorId",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "EsReenganchado",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "PrestamoAnteriorId",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "EsLineaCredito",
                table: "CondicionesCredito");

            migrationBuilder.DropColumn(
                name: "Flexibilizado",
                table: "CondicionesCredito");

            migrationBuilder.DropColumn(
                name: "EsExterno",
                table: "Cargos");

            migrationBuilder.DropColumn(
                name: "Porcentaje",
                table: "Cargos");
        }
    }
}
