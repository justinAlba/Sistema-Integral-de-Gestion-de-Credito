using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase20_GarantiaEstructuradaVehiculoInmueble : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnioConstruccion",
                table: "Garantias",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Asegurada",
                table: "Garantias",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Aseguradora",
                table: "Garantias",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CarpetaImagenes",
                table: "Garantias",
                type: "nvarchar(260)",
                maxLength: 260,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DireccionPropiedad",
                table: "Garantias",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EsNueva",
                table: "Garantias",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaPoliza",
                table: "Garantias",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaRecibida",
                table: "Garantias",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GaranteId",
                table: "Garantias",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdAlterno",
                table: "Garantias",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notas",
                table: "Garantias",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroPoliza",
                table: "Garantias",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroRegistro",
                table: "Garantias",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Propietario",
                table: "Garantias",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "VencePoliza",
                table: "Garantias",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GarantiasInmueble",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GarantiaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroSolar = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NumeroManzana = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Porcion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NumeroLibro = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NumeroFolio = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ProvinciaId = table.Column<int>(type: "int", nullable: true),
                    MunicipioId = table.Column<int>(type: "int", nullable: true),
                    PropiedadesVivienda = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EstadoVivienda = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Extension = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Parcela = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    DistritoCatastral = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Limites = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValorTerreno = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AreaTerreno = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ValorConstruccion = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AreaConstruccion = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarantiasInmueble", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GarantiasInmueble_Garantias_GarantiaId",
                        column: x => x.GarantiaId,
                        principalTable: "Garantias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GarantiasInmueble_Municipios_MunicipioId",
                        column: x => x.MunicipioId,
                        principalTable: "Municipios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GarantiasInmueble_Provincias_ProvinciaId",
                        column: x => x.ProvinciaId,
                        principalTable: "Provincias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GarantiasVehiculo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GarantiaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Marca = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Modelo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Anio = table.Column<int>(type: "int", nullable: true),
                    Chasis = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NumeroMotor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NumeroSerie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmisionMatricula = table.Column<DateOnly>(type: "date", nullable: true),
                    Placa = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Puertas = table.Column<int>(type: "int", nullable: true),
                    Pasajeros = table.Column<int>(type: "int", nullable: true),
                    Cilindros = table.Column<int>(type: "int", nullable: true),
                    DuenoMatricula = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CedulaDuenoMatricula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EsPropio = table.Column<bool>(type: "bit", nullable: false),
                    NombreVendedor = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DireccionVendedor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CedulaVendedor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RncPersonaFisicaVendedor = table.Column<bool>(type: "bit", nullable: false),
                    FinanciadoPor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TelefonoVendedor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CompradoACredito = table.Column<bool>(type: "bit", nullable: false),
                    MatriculaConOposicion = table.Column<bool>(type: "bit", nullable: false),
                    ValorOrganismoRecaudador = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ValorVenta = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarantiasVehiculo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GarantiasVehiculo_Garantias_GarantiaId",
                        column: x => x.GarantiaId,
                        principalTable: "Garantias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_GaranteId",
                table: "Garantias",
                column: "GaranteId");

            migrationBuilder.CreateIndex(
                name: "IX_GarantiasInmueble_GarantiaId",
                table: "GarantiasInmueble",
                column: "GarantiaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GarantiasInmueble_MunicipioId",
                table: "GarantiasInmueble",
                column: "MunicipioId");

            migrationBuilder.CreateIndex(
                name: "IX_GarantiasInmueble_ProvinciaId",
                table: "GarantiasInmueble",
                column: "ProvinciaId");

            migrationBuilder.CreateIndex(
                name: "IX_GarantiasVehiculo_Chasis",
                table: "GarantiasVehiculo",
                column: "Chasis");

            migrationBuilder.CreateIndex(
                name: "IX_GarantiasVehiculo_GarantiaId",
                table: "GarantiasVehiculo",
                column: "GarantiaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GarantiasVehiculo_Placa",
                table: "GarantiasVehiculo",
                column: "Placa");

            migrationBuilder.AddForeignKey(
                name: "FK_Garantias_Clientes_GaranteId",
                table: "Garantias",
                column: "GaranteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Garantias_Clientes_GaranteId",
                table: "Garantias");

            migrationBuilder.DropTable(
                name: "GarantiasInmueble");

            migrationBuilder.DropTable(
                name: "GarantiasVehiculo");

            migrationBuilder.DropIndex(
                name: "IX_Garantias_GaranteId",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "AnioConstruccion",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "Asegurada",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "Aseguradora",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "CarpetaImagenes",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "DireccionPropiedad",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "EsNueva",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "FechaPoliza",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "FechaRecibida",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "GaranteId",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "IdAlterno",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "Notas",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "NumeroPoliza",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "NumeroRegistro",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "Propietario",
                table: "Garantias");

            migrationBuilder.DropColumn(
                name: "VencePoliza",
                table: "Garantias");
        }
    }
}
