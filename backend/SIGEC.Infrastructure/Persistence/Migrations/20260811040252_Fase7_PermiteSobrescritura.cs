using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase7_PermiteSobrescritura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000004"),
                column: "PermiteSobrescritura",
                value: true);

            migrationBuilder.UpdateData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000005"),
                column: "PermiteSobrescritura",
                value: true);

            migrationBuilder.UpdateData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000009"),
                column: "PermiteSobrescritura",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000004"),
                column: "PermiteSobrescritura",
                value: false);

            migrationBuilder.UpdateData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000005"),
                column: "PermiteSobrescritura",
                value: false);

            migrationBuilder.UpdateData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000009"),
                column: "PermiteSobrescritura",
                value: false);
        }
    }
}
