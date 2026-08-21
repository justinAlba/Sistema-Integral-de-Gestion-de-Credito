using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase22_DestinoAdministrarPermiso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permisos",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Modulo", "Nombre" },
                values: new object[] { 22, true, "Destino.Administrar", null, "Destino", "Administrar destinos de crédito (finalidades)" });

            migrationBuilder.InsertData(
                table: "RolesPermisos",
                columns: new[] { "PermisoId", "RolId", "FechaAsignacion" },
                values: new object[] { 22, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 22, 5 });

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 22);
        }
    }
}
