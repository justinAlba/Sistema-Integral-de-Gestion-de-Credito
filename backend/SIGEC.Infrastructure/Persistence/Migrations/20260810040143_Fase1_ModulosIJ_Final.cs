using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase1_ModulosIJ_Final : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prestamos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroPrestamo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CondicionCreditoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MontoDesembolsado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoNetoDesembolsado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaDesembolso = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    MetodoDesembolso = table.Column<int>(type: "int", nullable: false),
                    CuentaDestino = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SaldoCapital = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiasMoraActual = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Estado = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UsuarioDesembolsoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestamos", x => x.Id);
                    table.CheckConstraint("CK_Prestamos_Estado", "[Estado] BETWEEN 1 AND 4");
                    table.CheckConstraint("CK_Prestamos_MetodoDesembolso", "[MetodoDesembolso] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_Prestamos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_CondicionesCredito_CondicionCreditoId",
                        column: x => x.CondicionCreditoId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_Usuarios_UsuarioDesembolsoId",
                        column: x => x.UsuarioDesembolsoId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PropuestasCredito",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EvaluacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CondicionSolicitadaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CondicionRecomendadaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CondicionAprobadaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MotivoRecomendacion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RespuestaAnalista = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    FechaPropuesta = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropuestasCredito", x => x.Id);
                    table.CheckConstraint("CK_PropuestasCredito_RespuestaAnalista", "[RespuestaAnalista] BETWEEN 0 AND 3");
                    table.ForeignKey(
                        name: "FK_PropuestasCredito_CondicionesCredito_CondicionAprobadaId",
                        column: x => x.CondicionAprobadaId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropuestasCredito_CondicionesCredito_CondicionRecomendadaId",
                        column: x => x.CondicionRecomendadaId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropuestasCredito_CondicionesCredito_CondicionSolicitadaId",
                        column: x => x.CondicionSolicitadaId,
                        principalTable: "CondicionesCredito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropuestasCredito_Evaluaciones_EvaluacionId",
                        column: x => x.EvaluacionId,
                        principalTable: "Evaluaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropuestasCredito_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropuestasCredito_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropuestasCredito_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ValidacionesGarantia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GarantiaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Existe = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TasacionVigente = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CubreMonto = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DocumentacionCompleta = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Aprobada = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UsuarioValidacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaValidacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsuarioCreacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioModificacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValidacionesGarantia", x => x.Id);
                    table.CheckConstraint("CK_ValidacionesGarantia_Aprobada", "[Aprobada] = CASE WHEN [Existe] = 1 AND [TasacionVigente] = 1 AND [CubreMonto] = 1 AND [DocumentacionCompleta] = 1 THEN 1 ELSE 0 END");
                    table.ForeignKey(
                        name: "FK_ValidacionesGarantia_Garantias_GarantiaId",
                        column: x => x.GarantiaId,
                        principalTable: "Garantias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValidacionesGarantia_Solicitudes_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "Solicitudes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValidacionesGarantia_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValidacionesGarantia_Usuarios_UsuarioModificacionId",
                        column: x => x.UsuarioModificacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValidacionesGarantia_Usuarios_UsuarioValidacionId",
                        column: x => x.UsuarioValidacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cuotas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrestamoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    FechaVencimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    Capital = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Interes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Seguro = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    Mora = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CuotaTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoPagado = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    SaldoPendiente = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cuotas", x => x.Id);
                    table.CheckConstraint("CK_Cuotas_Estado", "[Estado] BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_Cuotas_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NotasPrestamo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrestamoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    UsuarioAutorizaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotasPrestamo", x => x.Id);
                    table.CheckConstraint("CK_NotasPrestamo_Monto", "[Monto] > 0");
                    table.CheckConstraint("CK_NotasPrestamo_Tipo", "[Tipo] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_NotasPrestamo_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotasPrestamo_Usuarios_UsuarioAutorizaId",
                        column: x => x.UsuarioAutorizaId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrestamoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MetodoPago = table.Column<int>(type: "int", nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    UsuarioRegistroId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.Id);
                    table.CheckConstraint("CK_Pagos_MetodoPago", "[MetodoPago] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_Pagos_Monto", "[Monto] > 0");
                    table.ForeignKey(
                        name: "FK_Pagos_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pagos_Usuarios_UsuarioRegistroId",
                        column: x => x.UsuarioRegistroId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PagosCuotas",
                columns: table => new
                {
                    PagoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuotaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MontoAplicado = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagosCuotas", x => new { x.PagoId, x.CuotaId });
                    table.CheckConstraint("CK_PagosCuotas_MontoAplicado", "[MontoAplicado] > 0");
                    table.ForeignKey(
                        name: "FK_PagosCuotas_Cuotas_CuotaId",
                        column: x => x.CuotaId,
                        principalTable: "Cuotas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PagosCuotas_Pagos_PagoId",
                        column: x => x.PagoId,
                        principalTable: "Pagos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Garantias_PrestamoId",
                table: "Garantias",
                column: "PrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_Estado",
                table: "Cuotas",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_FechaVencimiento",
                table: "Cuotas",
                column: "FechaVencimiento");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_PrestamoId",
                table: "Cuotas",
                column: "PrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_PrestamoId_Numero",
                table: "Cuotas",
                columns: new[] { "PrestamoId", "Numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotasPrestamo_Fecha",
                table: "NotasPrestamo",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_NotasPrestamo_PrestamoId",
                table: "NotasPrestamo",
                column: "PrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_NotasPrestamo_UsuarioAutorizaId",
                table: "NotasPrestamo",
                column: "UsuarioAutorizaId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_Fecha",
                table: "Pagos",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_PrestamoId",
                table: "Pagos",
                column: "PrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_UsuarioRegistroId",
                table: "Pagos",
                column: "UsuarioRegistroId");

            migrationBuilder.CreateIndex(
                name: "IX_PagosCuotas_CuotaId",
                table: "PagosCuotas",
                column: "CuotaId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_ClienteId",
                table: "Prestamos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_CondicionCreditoId",
                table: "Prestamos",
                column: "CondicionCreditoId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_DiasMoraActual",
                table: "Prestamos",
                column: "DiasMoraActual");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_Estado",
                table: "Prestamos",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_FechaDesembolso",
                table: "Prestamos",
                column: "FechaDesembolso");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_NumeroPrestamo",
                table: "Prestamos",
                column: "NumeroPrestamo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_SaldoCapital",
                table: "Prestamos",
                column: "SaldoCapital");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_SolicitudId",
                table: "Prestamos",
                column: "SolicitudId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_UsuarioCreacionId",
                table: "Prestamos",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_UsuarioDesembolsoId",
                table: "Prestamos",
                column: "UsuarioDesembolsoId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_UsuarioModificacionId",
                table: "Prestamos",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_CondicionAprobadaId",
                table: "PropuestasCredito",
                column: "CondicionAprobadaId");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_CondicionRecomendadaId",
                table: "PropuestasCredito",
                column: "CondicionRecomendadaId");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_CondicionSolicitadaId",
                table: "PropuestasCredito",
                column: "CondicionSolicitadaId");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_EvaluacionId",
                table: "PropuestasCredito",
                column: "EvaluacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_FechaPropuesta",
                table: "PropuestasCredito",
                column: "FechaPropuesta");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_SolicitudId",
                table: "PropuestasCredito",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_UsuarioCreacionId",
                table: "PropuestasCredito",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasCredito_UsuarioModificacionId",
                table: "PropuestasCredito",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesGarantia_Aprobada",
                table: "ValidacionesGarantia",
                column: "Aprobada");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesGarantia_GarantiaId",
                table: "ValidacionesGarantia",
                column: "GarantiaId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesGarantia_SolicitudId",
                table: "ValidacionesGarantia",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesGarantia_UsuarioCreacionId",
                table: "ValidacionesGarantia",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesGarantia_UsuarioModificacionId",
                table: "ValidacionesGarantia",
                column: "UsuarioModificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidacionesGarantia_UsuarioValidacionId",
                table: "ValidacionesGarantia",
                column: "UsuarioValidacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Garantias_Prestamos_PrestamoId",
                table: "Garantias",
                column: "PrestamoId",
                principalTable: "Prestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Garantias_Prestamos_PrestamoId",
                table: "Garantias");

            migrationBuilder.DropTable(
                name: "NotasPrestamo");

            migrationBuilder.DropTable(
                name: "PagosCuotas");

            migrationBuilder.DropTable(
                name: "PropuestasCredito");

            migrationBuilder.DropTable(
                name: "ValidacionesGarantia");

            migrationBuilder.DropTable(
                name: "Cuotas");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Garantias_PrestamoId",
                table: "Garantias");
        }
    }
}
