using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialClientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoDocumento = table.Column<int>(type: "int", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    Sexo = table.Column<int>(type: "int", nullable: false),
                    Nacionalidad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    EstadoCivil = table.Column<int>(type: "int", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TelefonoAlterno = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Provincia = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Municipio = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Sector = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ConyugeNombres = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ConyugeApellidos = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ConyugeDocumento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ConyugeTelefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ConyugeOcupacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActividadesEconomicas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SituacionLaboral = table.Column<int>(type: "int", nullable: false),
                    NombreEmpresaEmpleador = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CargoOcupacion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TiempoLaborandoMeses = table.Column<int>(type: "int", nullable: true),
                    TelefonoEmpleador = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NombreNegocioPropio = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    TipoNegocio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TiempoNegocioMeses = table.Column<int>(type: "int", nullable: true),
                    IngresoMensual = table.Column<decimal>(type: "decimal(14,2)", nullable: false),
                    OtrosIngresosMensuales = table.Column<decimal>(type: "decimal(14,2)", nullable: false),
                    TieneAhorros = table.Column<bool>(type: "bit", nullable: false),
                    MontoAhorros = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    RecibeRemesas = table.Column<bool>(type: "bit", nullable: false),
                    MontoRemesasMensual = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    CantidadDependientes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActividadesEconomicas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActividadesEconomicas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmpresasParticipacion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NombreEmpresa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rnc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TipoRelacion = table.Column<int>(type: "int", nullable: false),
                    PorcentajeParticipacion = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    ActividadEmpresa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpresasParticipacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmpresasParticipacion_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActividadesEconomicas_ClienteId",
                table: "ActividadesEconomicas",
                column: "ClienteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_NumeroDocumento",
                table: "Clientes",
                column: "NumeroDocumento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmpresasParticipacion_ClienteId",
                table: "EmpresasParticipacion",
                column: "ClienteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActividadesEconomicas");

            migrationBuilder.DropTable(
                name: "EmpresasParticipacion");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
