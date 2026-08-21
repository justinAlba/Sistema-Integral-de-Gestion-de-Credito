using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase12_CatalogoGeograficoCompleto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Provincias",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre" },
                values: new object[,]
                {
                    { 13, true, "02", "Azua" },
                    { 14, true, "03", "Bahoruco" },
                    { 15, true, "05", "Dajabón" },
                    { 16, true, "07", "Elías Piña" },
                    { 17, true, "08", "El Seibo" },
                    { 18, true, "19", "Hato Mayor" },
                    { 19, true, "30", "Hermanas Mirabal" },
                    { 20, true, "10", "Independencia" },
                    { 21, true, "14", "María Trinidad Sánchez" },
                    { 22, true, "28", "Monseñor Nouel" },
                    { 23, true, "15", "Monte Cristi" },
                    { 24, true, "29", "Monte Plata" },
                    { 25, true, "16", "Pedernales" },
                    { 26, true, "17", "Peravia" },
                    { 27, true, "20", "Samaná" },
                    { 28, true, "23", "Sánchez Ramírez" },
                    { 29, true, "31", "San José de Ocoa" },
                    { 30, true, "21", "San Juan" },
                    { 31, true, "26", "Santiago Rodríguez" },
                    { 32, true, "27", "Valverde" }
                });

            migrationBuilder.InsertData(
                table: "Sectores",
                columns: new[] { "Id", "Activo", "Codigo", "MunicipioId", "Nombre" },
                values: new object[,]
                {
                    { 14, true, "320201", 3, "Centro" },
                    { 15, true, "320301", 4, "Centro" },
                    { 16, true, "320401", 5, "Centro" },
                    { 17, true, "320501", 6, "Centro" },
                    { 18, true, "250201", 8, "Centro" },
                    { 19, true, "250301", 9, "Centro" },
                    { 20, true, "130201", 11, "Centro" },
                    { 21, true, "130301", 12, "Centro" },
                    { 22, true, "180101", 13, "Centro" },
                    { 23, true, "180201", 14, "Centro" },
                    { 24, true, "220101", 15, "Centro" },
                    { 25, true, "220201", 16, "Centro" },
                    { 26, true, "110101", 17, "Centro" },
                    { 27, true, "110201", 18, "Centro" },
                    { 28, true, "240101", 19, "Centro" },
                    { 29, true, "060101", 20, "Centro" },
                    { 30, true, "090101", 21, "Centro" },
                    { 31, true, "120101", 22, "Centro" },
                    { 32, true, "040101", 23, "Centro" }
                });

            migrationBuilder.InsertData(
                table: "Municipios",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "ProvinciaId" },
                values: new object[,]
                {
                    { 24, true, "0201", "Azua de Compostela", 13 },
                    { 25, true, "0301", "Neiba", 14 },
                    { 26, true, "0501", "Dajabón", 15 },
                    { 27, true, "0701", "Comendador", 16 },
                    { 28, true, "0801", "Santa Cruz de El Seibo", 17 },
                    { 29, true, "1901", "Hato Mayor del Rey", 18 },
                    { 30, true, "3001", "Salcedo", 19 },
                    { 31, true, "1001", "Jimaní", 20 },
                    { 32, true, "1401", "Nagua", 21 },
                    { 33, true, "2801", "Bonao", 22 },
                    { 34, true, "1501", "Monte Cristi", 23 },
                    { 35, true, "2901", "Monte Plata", 24 },
                    { 36, true, "1601", "Pedernales", 25 },
                    { 37, true, "1701", "Baní", 26 },
                    { 38, true, "2001", "Samaná", 27 },
                    { 39, true, "2301", "Cotuí", 28 },
                    { 40, true, "3101", "San José de Ocoa", 29 },
                    { 41, true, "2101", "San Juan de la Maguana", 30 },
                    { 42, true, "2601", "San Ignacio de Sabaneta", 31 },
                    { 43, true, "2701", "Mao", 32 }
                });

            migrationBuilder.InsertData(
                table: "Sectores",
                columns: new[] { "Id", "Activo", "Codigo", "MunicipioId", "Nombre" },
                values: new object[,]
                {
                    { 33, true, "020101", 24, "Centro" },
                    { 34, true, "030101", 25, "Centro" },
                    { 35, true, "050101", 26, "Centro" },
                    { 36, true, "070101", 27, "Centro" },
                    { 37, true, "080101", 28, "Centro" },
                    { 38, true, "190101", 29, "Centro" },
                    { 39, true, "300101", 30, "Centro" },
                    { 40, true, "100101", 31, "Centro" },
                    { 41, true, "140101", 32, "Centro" },
                    { 42, true, "280101", 33, "Centro" },
                    { 43, true, "150101", 34, "Centro" },
                    { 44, true, "290101", 35, "Centro" },
                    { 45, true, "160101", 36, "Centro" },
                    { 46, true, "170101", 37, "Centro" },
                    { 47, true, "200101", 38, "Centro" },
                    { 48, true, "230101", 39, "Centro" },
                    { 49, true, "310101", 40, "Centro" },
                    { 50, true, "210101", 41, "Centro" },
                    { 51, true, "260101", 42, "Centro" },
                    { 52, true, "270101", 43, "Centro" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 32);
        }
    }
}
