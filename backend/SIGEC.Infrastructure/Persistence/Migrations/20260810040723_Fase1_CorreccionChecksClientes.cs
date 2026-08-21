using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase1_CorreccionChecksClientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_Estado",
                table: "Clientes",
                sql: "[Estado] BETWEEN 1 AND 3");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_EstadoCivil",
                table: "Clientes",
                sql: "[EstadoCivil] BETWEEN 1 AND 5");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_Sexo",
                table: "Clientes",
                sql: "[Sexo] BETWEEN 1 AND 2");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_TipoDocumento",
                table: "Clientes",
                sql: "[TipoDocumento] BETWEEN 1 AND 3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_Estado",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_EstadoCivil",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_Sexo",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_TipoDocumento",
                table: "Clientes");
        }
    }
}
