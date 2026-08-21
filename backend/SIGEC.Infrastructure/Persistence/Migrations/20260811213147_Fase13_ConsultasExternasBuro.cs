using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase13_ConsultasExternasBuro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsultasExternasBuro",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroCedula = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Proveedor = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    CantidadCuentas = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    RespuestaCruda = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaConsulta = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioConsultaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsultasExternasBuro", x => x.Id);
                    table.CheckConstraint("CK_ConsultasExternasBuro_Score", "[Score] BETWEEN 150 AND 950");
                    table.ForeignKey(
                        name: "FK_ConsultasExternasBuro_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsultasExternasBuro_Usuarios_UsuarioConsultaId",
                        column: x => x.UsuarioConsultaId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasExternasBuro_ClienteId",
                table: "ConsultasExternasBuro",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasExternasBuro_NumeroCedula_FechaConsulta",
                table: "ConsultasExternasBuro",
                columns: new[] { "NumeroCedula", "FechaConsulta" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasExternasBuro_UsuarioConsultaId",
                table: "ConsultasExternasBuro",
                column: "UsuarioConsultaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsultasExternasBuro");
        }
    }
}
