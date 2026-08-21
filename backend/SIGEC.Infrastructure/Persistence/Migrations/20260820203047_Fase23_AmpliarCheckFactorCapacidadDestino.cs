using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase23_AmpliarCheckFactorCapacidadDestino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_DestinosCredito_Factor",
                table: "DestinosCredito");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DestinosCredito_Factor",
                table: "DestinosCredito",
                sql: "[FactorCapacidad] BETWEEN 0 AND 2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_DestinosCredito_Factor",
                table: "DestinosCredito");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DestinosCredito_Factor",
                table: "DestinosCredito",
                sql: "[FactorCapacidad] BETWEEN 0.90 AND 1.05");
        }
    }
}
