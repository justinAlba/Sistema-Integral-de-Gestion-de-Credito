using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase14_ExclusionCuentasBuroCapacidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CuentasExcluidasCarga",
                columns: table => new
                {
                    CapacidadPagoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuentaBuroId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuotaExcluida = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuentasExcluidasCarga", x => new { x.CapacidadPagoId, x.CuentaBuroId });
                    table.ForeignKey(
                        name: "FK_CuentasExcluidasCarga_CapacidadPago_CapacidadPagoId",
                        column: x => x.CapacidadPagoId,
                        principalTable: "CapacidadPago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CuentasExcluidasCarga_CuentasBuro_CuentaBuroId",
                        column: x => x.CuentaBuroId,
                        principalTable: "CuentasBuro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CuentasExcluidasCarga_CuentaBuroId",
                table: "CuentasExcluidasCarga",
                column: "CuentaBuroId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CuentasExcluidasCarga");
        }
    }
}
