using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase23_FactorCapacidadDestinoConfigurable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AjusteFactorAprecioGarantia",
                table: "PoliticasCredito",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: 0.05m);

            migrationBuilder.AddColumn<decimal>(
                name: "AjusteFactorConsume",
                table: "PoliticasCredito",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: -0.05m);

            migrationBuilder.AddColumn<decimal>(
                name: "AjusteFactorDiscrecional",
                table: "PoliticasCredito",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: -0.03m);

            migrationBuilder.AddColumn<decimal>(
                name: "AjusteFactorGastosRecurrentes",
                table: "PoliticasCredito",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: -0.05m);

            migrationBuilder.AddColumn<decimal>(
                name: "AjusteFactorProductivo",
                table: "PoliticasCredito",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: 0.05m);

            migrationBuilder.AddColumn<decimal>(
                name: "FactorCapacidadBase",
                table: "PoliticasCredito",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: 1.00m);

            migrationBuilder.AddColumn<decimal>(
                name: "FactorDestinoMinimo",
                table: "PoliticasCredito",
                type: "decimal(9,4)",
                nullable: false,
                defaultValue: 0.90m);

            migrationBuilder.UpdateData(
                table: "PoliticasCredito",
                keyColumn: "Id",
                keyValue: new Guid("25000000-0000-0000-0000-000000000001"),
                columns: new[] { "AjusteFactorAprecioGarantia", "AjusteFactorConsume", "AjusteFactorDiscrecional", "AjusteFactorGastosRecurrentes", "AjusteFactorProductivo", "FactorCapacidadBase", "FactorDestinoMinimo" },
                values: new object[] { 0.05m, -0.05m, -0.03m, -0.05m, 0.05m, 1.00m, 0.90m });

            migrationBuilder.AddCheckConstraint(
                name: "CK_PoliticasCredito_FactorDestinoRango",
                table: "PoliticasCredito",
                sql: "[FactorDestinoMinimo] <= [FactorDestinoMaximo]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PoliticasCredito_FactorDestinoRango",
                table: "PoliticasCredito");

            migrationBuilder.DropColumn(
                name: "AjusteFactorAprecioGarantia",
                table: "PoliticasCredito");

            migrationBuilder.DropColumn(
                name: "AjusteFactorConsume",
                table: "PoliticasCredito");

            migrationBuilder.DropColumn(
                name: "AjusteFactorDiscrecional",
                table: "PoliticasCredito");

            migrationBuilder.DropColumn(
                name: "AjusteFactorGastosRecurrentes",
                table: "PoliticasCredito");

            migrationBuilder.DropColumn(
                name: "AjusteFactorProductivo",
                table: "PoliticasCredito");

            migrationBuilder.DropColumn(
                name: "FactorCapacidadBase",
                table: "PoliticasCredito");

            migrationBuilder.DropColumn(
                name: "FactorDestinoMinimo",
                table: "PoliticasCredito");
        }
    }
}
