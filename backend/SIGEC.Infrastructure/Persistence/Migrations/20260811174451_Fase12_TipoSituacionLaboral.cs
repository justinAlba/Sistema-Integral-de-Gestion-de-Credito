using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase12_TipoSituacionLaboral : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoSituacionLaboral",
                table: "ActividadesEconomicas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_ActividadesEconomicas_TipoSituacionLaboral",
                table: "ActividadesEconomicas",
                sql: "[TipoSituacionLaboral] BETWEEN 1 AND 5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_ActividadesEconomicas_TipoSituacionLaboral",
                table: "ActividadesEconomicas");

            migrationBuilder.DropColumn(
                name: "TipoSituacionLaboral",
                table: "ActividadesEconomicas");
        }
    }
}
