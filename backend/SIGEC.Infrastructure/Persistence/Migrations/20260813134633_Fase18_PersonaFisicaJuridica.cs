using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase18_PersonaFisicaJuridica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_EstadoCivil",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_Sexo",
                table: "Clientes");

            migrationBuilder.AlterColumn<int>(
                name: "Sexo",
                table: "Clientes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FechaNacimiento",
                table: "Clientes",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<int>(
                name: "EstadoCivil",
                table: "Clientes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "TipoPersona",
                table: "Clientes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_EstadoCivil",
                table: "Clientes",
                sql: "[EstadoCivil] IS NULL OR [EstadoCivil] BETWEEN 1 AND 5");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_Sexo",
                table: "Clientes",
                sql: "[Sexo] IS NULL OR [Sexo] BETWEEN 1 AND 2");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_TipoPersona",
                table: "Clientes",
                sql: "[TipoPersona] BETWEEN 1 AND 2");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_TipoPersona_TipoDocumento",
                table: "Clientes",
                sql: "([TipoPersona] = 1 AND [TipoDocumento] IN (1, 2)) OR ([TipoPersona] = 2 AND [TipoDocumento] = 3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_EstadoCivil",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_Sexo",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_TipoPersona",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_TipoPersona_TipoDocumento",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "TipoPersona",
                table: "Clientes");

            migrationBuilder.AlterColumn<int>(
                name: "Sexo",
                table: "Clientes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FechaNacimiento",
                table: "Clientes",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EstadoCivil",
                table: "Clientes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_EstadoCivil",
                table: "Clientes",
                sql: "[EstadoCivil] BETWEEN 1 AND 5");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_Sexo",
                table: "Clientes",
                sql: "[Sexo] BETWEEN 1 AND 2");
        }
    }
}
