using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase13_QuitarMontoMaximoSinComite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MontoMaximoSinComite",
                table: "PoliticasCredito");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MontoMaximoSinComite",
                table: "PoliticasCredito",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "PoliticasCredito",
                keyColumn: "Id",
                keyValue: new Guid("25000000-0000-0000-0000-000000000001"),
                column: "MontoMaximoSinComite",
                value: 1000000m);
        }
    }
}
