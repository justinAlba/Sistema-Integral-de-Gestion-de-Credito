using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarOrigenDatoCoreASigec : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OrigenesDato",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "SIGEC");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OrigenesDato",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "Core financiero");
        }
    }
}
