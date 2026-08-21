using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIGEC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase2_SeedsYAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Acreedores",
                columns: new[] { "Id", "Activo", "Codigo", "EsInterno", "Nombre", "TipoInstitucion" },
                values: new object[] { 1, true, "COOP_PROPIA", true, "Cooperativa (institución propia)", "Cooperativa" });

            migrationBuilder.InsertData(
                table: "Acreedores",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "TipoInstitucion" },
                values: new object[,]
                {
                    { 2, true, "BANRESERVAS", "Banco de Reservas de la República Dominicana", "Banco Múltiple" },
                    { 3, true, "POPULAR", "Banco Popular Dominicano", "Banco Múltiple" },
                    { 4, true, "BHD", "Banco BHD", "Banco Múltiple" },
                    { 5, true, "SCOTIABANK", "Scotiabank República Dominicana", "Banco Múltiple" },
                    { 6, true, "SANTA_CRUZ", "Banco Santa Cruz", "Banco Múltiple" },
                    { 7, true, "APAP", "Asociación Popular de Ahorros y Préstamos", "Asociación de Ahorros y Préstamos" },
                    { 8, true, "ADEMI", "Banco ADEMI", "Banco Múltiple" },
                    { 9, true, "CLARO", "Claro (Compañía Dominicana de Teléfonos)", "Telecomunicaciones" },
                    { 10, true, "ALTICE", "Altice Dominicana", "Telecomunicaciones" }
                });

            migrationBuilder.InsertData(
                table: "ClasificacionesPrestamo",
                columns: new[] { "Id", "Activo", "Codigo", "DiasMoraDesde", "DiasMoraHasta", "Nombre", "PorcentajeProvision" },
                values: new object[,]
                {
                    { 1, true, "A", 0, 30, "Normal", 1.0m },
                    { 2, true, "B", 31, 60, "Mención especial", 5.0m },
                    { 3, true, "C", 61, 90, "Subnormal", 20.0m },
                    { 4, true, "D", 91, 180, "Dudoso cobro", 50.0m },
                    { 5, true, "E", 181, null, "Pérdida", 100.0m }
                });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "Codigo", "FactorCapacidad", "Nombre", "PermiteReintegro", "PuntajeScoring" },
                values: new object[] { 1, true, "CONSOLIDACION", 1.00m, "Consolidación de deudas", true, 4m });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "BienSeAprecia", "Codigo", "FactorCapacidad", "Nombre", "PuntajeScoring", "RequiereEvidenciaUso", "RequiereGarantia", "SirveComoGarantia" },
                values: new object[] { 2, true, true, "SOLAR", 1.05m, "Adquisición de solar / terreno", 4m, true, true, true });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "BienSeAprecia", "Codigo", "FactorCapacidad", "Nombre", "PuntajeScoring", "RequiereEvidenciaUso", "RequiereGarantia", "RequiereSeguro", "SirveComoGarantia" },
                values: new object[] { 3, true, true, "VIVIENDA", 1.05m, "Adquisición de vivienda", 4m, true, true, true, true });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "BienSeAprecia", "Codigo", "FactorCapacidad", "Nombre", "PuntajeScoring", "RequiereEvidenciaUso" },
                values: new object[] { 4, true, true, "REMODELACION", 1.00m, "Remodelación / mejora de vivienda", 3m, true });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "Codigo", "EsProductivo", "FactorCapacidad", "Nombre", "PuntajeScoring", "RequiereEvidenciaUso" },
                values: new object[] { 5, true, "NEGOCIO", true, 1.05m, "Negocio / capital de trabajo", 3m, true });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "Codigo", "FactorCapacidad", "Nombre", "PuntajeScoring", "RequiereEvidenciaUso" },
                values: new object[] { 6, true, "EDUCACION", 1.00m, "Educación", 3m, true });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "Codigo", "FactorCapacidad", "Nombre", "PuntajeScoring" },
                values: new object[] { 7, true, "SALUD", 1.00m, "Salud / emergencia", 3m });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "Codigo", "FactorCapacidad", "GeneraGastosRecurrentes", "Nombre", "PuntajeScoring", "RequiereEvidenciaUso", "RequiereGarantia", "RequiereSeguro", "RiesgoDeterioro", "SirveComoGarantia" },
                values: new object[] { 8, true, "VEHICULO", 0.95m, true, "Vehículo", 2m, true, true, true, true, true });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "BienSeConsume", "Codigo", "FactorCapacidad", "Nombre", "PuntajeScoring" },
                values: new object[] { 9, true, true, "CONSUMO", 0.95m, "Consumo / gastos personales", 1m });

            migrationBuilder.InsertData(
                table: "DestinosCredito",
                columns: new[] { "Id", "Activo", "BienSeConsume", "Codigo", "EsDiscrecional", "FactorCapacidad", "Nombre" },
                values: new object[] { 10, true, true, "VIAJE", true, 0.92m, "Viaje / vacaciones" });

            migrationBuilder.InsertData(
                table: "GruposGarantia",
                columns: new[] { "Id", "Activo", "CoberturaMinima", "Codigo", "Nombre", "PuntajeScoring" },
                values: new object[,]
                {
                    { 1, true, 1.30m, "BIENES_RAICES", "Bienes raíces", 3m },
                    { 2, true, 1.00m, "DEPOSITO_PIGNORADO", "Depósito pignorado", 3m },
                    { 3, true, 1.20m, "VEHICULOS", "Vehículos", 2m },
                    { 4, true, 1.50m, "OTRAS", "Otras garantías prendarias", 1m }
                });

            migrationBuilder.InsertData(
                table: "Monedas",
                columns: new[] { "Id", "Activo", "Codigo", "EsLocal", "Nombre", "Simbolo" },
                values: new object[] { 1, true, "DOP", true, "Peso dominicano", "RD$" });

            migrationBuilder.InsertData(
                table: "Monedas",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "Simbolo" },
                values: new object[] { 2, true, "USD", "Dólar estadounidense", "US$" });

            migrationBuilder.InsertData(
                table: "OrigenesDato",
                columns: new[] { "Id", "Activo", "BloqueaEvaluacion", "Codigo", "Descripcion", "Nombre" },
                values: new object[] { 1, true, true, "EXPEDIENTE", "Datos KYC del socio. Sin expediente completo no se evalúa.", "Expediente del socio" });

            migrationBuilder.InsertData(
                table: "OrigenesDato",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Nombre" },
                values: new object[] { 2, true, "CORE", "Historial interno de préstamos y cuotas. Si no hay historial, se lee como \"sin historial\".", "Core financiero" });

            migrationBuilder.InsertData(
                table: "OrigenesDato",
                columns: new[] { "Id", "Activo", "BloqueaEvaluacion", "Codigo", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 3, true, true, "BURO", "Consulta a DataCrédito. Sin consulta vigente no se evalúa.", "Buró de crédito" },
                    { 4, true, true, "SOLICITUD", "Lo que pide el socio: monto, plazo, finalidad.", "Solicitud de crédito" }
                });

            migrationBuilder.InsertData(
                table: "OrigenesDato",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Nombre" },
                values: new object[] { 5, true, "GARANTIA", "Grupo de garantía asignado a la solicitud. Bloquea sólo si el producto exige garantía (condición evaluada por el motor, no por este flag).", "Garantía" });

            migrationBuilder.InsertData(
                table: "Permisos",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Modulo", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Evaluacion.Ver", null, "Evaluacion", "Ver evaluaciones" },
                    { 2, true, "Evaluacion.Evaluar", null, "Evaluacion", "Evaluar solicitudes" },
                    { 3, true, "Evaluacion.Sobrescribir", null, "Evaluacion", "Sobrescribir evaluación" },
                    { 4, true, "Evaluacion.Decidir", null, "Evaluacion", "Decidir sobre una solicitud" },
                    { 5, true, "Modelo.Configurar", null, "Modelo", "Configurar modelo de scoring" },
                    { 6, true, "Buro.Consultar", null, "Buro", "Consultar buró de crédito" },
                    { 7, true, "Desembolso.Autorizar", null, "Desembolso", "Autorizar desembolso" },
                    { 8, true, "Catalogos.Administrar", null, "Catalogos", "Administrar catálogos" },
                    { 9, true, "Usuarios.Administrar", null, "Usuarios", "Administrar usuarios" }
                });

            migrationBuilder.InsertData(
                table: "Provincias",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "01", "Distrito Nacional" },
                    { 2, true, "32", "Santo Domingo" },
                    { 3, true, "25", "Santiago" },
                    { 4, true, "13", "La Vega" },
                    { 5, true, "18", "Puerto Plata" },
                    { 6, true, "22", "San Cristóbal" },
                    { 7, true, "11", "La Altagracia" },
                    { 8, true, "24", "San Pedro de Macorís" },
                    { 9, true, "06", "Duarte" },
                    { 10, true, "09", "Espaillat" },
                    { 11, true, "12", "La Romana" },
                    { 12, true, "04", "Barahona" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "ANALISTA", "Evalúa solicitudes y captura el expediente del socio.", "Analista de crédito" },
                    { 2, true, "SUPERVISOR", "Revisa y puede sobrescribir evaluaciones del analista.", "Supervisor" },
                    { 3, true, "OFICIAL_CREDITO", "Autoriza desembolsos y gestiona la relación con el socio.", "Oficial de crédito" },
                    { 4, true, "COMITE", "Decide sobre solicitudes que exceden el monto delegado.", "Comité de crédito" },
                    { 5, true, "ADMINISTRADOR", "Configura catálogos, modelo de scoring y usuarios.", "Administrador del sistema" }
                });

            migrationBuilder.InsertData(
                table: "SituacionesLaborales",
                columns: new[] { "Id", "Activo", "AniosMinimos", "Codigo", "Nombre", "PuntajeScoring" },
                values: new object[,]
                {
                    { 1, true, 2m, "ESTABLE", "Estable: 2 o más años en la misma empresa", 10m },
                    { 2, true, 0m, "REGULAR", "Regular: menos de 2 años laborando", 6m }
                });

            migrationBuilder.InsertData(
                table: "SituacionesLaborales",
                columns: new[] { "Id", "Activo", "AniosMinimos", "Codigo", "Nombre" },
                values: new object[] { 3, true, null, "DEFICIENTE", "Deficiente: ingresos esporádicos, no está laborando" });

            migrationBuilder.InsertData(
                table: "TiposDocumento",
                columns: new[] { "Id", "Activo", "AplicaACliente", "Codigo", "Nombre", "ObligatorioPorDefecto" },
                values: new object[] { 1, true, true, "CEDULA", "Cédula de identidad y electoral", true });

            migrationBuilder.InsertData(
                table: "TiposDocumento",
                columns: new[] { "Id", "Activo", "AplicaACliente", "Codigo", "Nombre" },
                values: new object[] { 2, true, true, "ACTA_MATRIMONIO", "Acta de matrimonio" });

            migrationBuilder.InsertData(
                table: "TiposDocumento",
                columns: new[] { "Id", "Activo", "AplicaACliente", "Codigo", "Nombre", "ObligatorioPorDefecto" },
                values: new object[] { 3, true, true, "CARTA_TRABAJO", "Carta de trabajo", true });

            migrationBuilder.InsertData(
                table: "TiposDocumento",
                columns: new[] { "Id", "Activo", "AplicaASolicitud", "Codigo", "Nombre" },
                values: new object[] { 4, true, true, "ESTADOS_FINANCIEROS", "Estados financieros" });

            migrationBuilder.InsertData(
                table: "TiposDocumento",
                columns: new[] { "Id", "Activo", "AplicaACliente", "Codigo", "Nombre", "ObligatorioPorDefecto" },
                values: new object[] { 5, true, true, "REFERENCIAS", "Referencias personales y comerciales", true });

            migrationBuilder.InsertData(
                table: "TiposDocumento",
                columns: new[] { "Id", "Activo", "AplicaASolicitud", "Codigo", "Nombre" },
                values: new object[,]
                {
                    { 6, true, true, "TASACION", "Tasación de garantía" },
                    { 7, true, true, "ACTO_GARANTIA", "Acto de constitución de garantía" }
                });

            migrationBuilder.InsertData(
                table: "TiposDocumento",
                columns: new[] { "Id", "Activo", "AplicaACliente", "Codigo", "Nombre", "ObligatorioPorDefecto" },
                values: new object[] { 8, true, true, "ESTADO_CUENTA", "Estado de cuenta bancario", true });

            migrationBuilder.InsertData(
                table: "TiposGarantia",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "RequiereTasacion", "VigenciaTasacionMeses" },
                values: new object[,]
                {
                    { 1, true, "HIPOTECARIA", "Hipotecaria", true, 12 },
                    { 2, true, "PRENDARIA", "Prendaria", true, 12 }
                });

            migrationBuilder.InsertData(
                table: "TiposGarantia",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "VigenciaTasacionMeses" },
                values: new object[,]
                {
                    { 3, true, "FIDUCIARIA", "Fiduciaria", null },
                    { 4, true, "OTRA", "Otra", null }
                });

            migrationBuilder.InsertData(
                table: "TiposProducto",
                columns: new[] { "Id", "Activo", "Codigo", "MontoMaximo", "MontoMinimo", "Nombre", "PlazoMaximoMeses", "PlazoMinimoMeses", "PuntajeScoring", "TasaAnualDefecto" },
                values: new object[] { 1, true, "CONSUMO", 500000m, 10000m, "Préstamo de consumo", 48, 6, 4m, 22.0m });

            migrationBuilder.InsertData(
                table: "TiposProducto",
                columns: new[] { "Id", "Activo", "Codigo", "ExigeGarantia", "MontoMaximo", "MontoMinimo", "Nombre", "PlazoMaximoMeses", "PlazoMinimoMeses", "PuntajeScoring", "TasaAnualDefecto" },
                values: new object[] { 2, true, "COMERCIAL", true, 3000000m, 50000m, "Préstamo comercial / capital de trabajo", 60, 6, 4m, 18.0m });

            migrationBuilder.InsertData(
                table: "TiposProducto",
                columns: new[] { "Id", "Activo", "AdmiteInicial", "Codigo", "ExigeGarantia", "MontoMaximo", "MontoMinimo", "Nombre", "PlazoMaximoMeses", "PlazoMinimoMeses", "PuntajeScoring", "TasaAnualDefecto" },
                values: new object[,]
                {
                    { 3, true, true, "HIPOTECARIO", true, 15000000m, 500000m, "Préstamo hipotecario", 240, 60, 4m, 12.5m },
                    { 4, true, true, "VEHICULAR", true, 4000000m, 200000m, "Préstamo vehicular", 72, 12, 4m, 15.0m }
                });

            migrationBuilder.InsertData(
                table: "TiposRelacionado",
                columns: new[] { "Id", "Activo", "Codigo", "ComputaIngresoPorDefecto", "EsUnicoPorSolicitud", "Nombre" },
                values: new object[] { 1, true, "TITULAR", true, true, "Titular" });

            migrationBuilder.InsertData(
                table: "TiposRelacionado",
                columns: new[] { "Id", "Activo", "Codigo", "ComputaIngresoPorDefecto", "Nombre" },
                values: new object[] { 2, true, "CODEUDOR", true, "Codeudor" });

            migrationBuilder.InsertData(
                table: "TiposRelacionado",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre" },
                values: new object[,]
                {
                    { 3, true, "FIADOR", "Fiador" },
                    { 4, true, "AVAL", "Aval" }
                });

            migrationBuilder.InsertData(
                table: "TiposRelacionado",
                columns: new[] { "Id", "Activo", "Codigo", "ComputaIngresoPorDefecto", "EsUnicoPorSolicitud", "Nombre" },
                values: new object[] { 5, true, "CONYUGE", true, true, "Cónyuge" });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Activo", "Apellidos", "CodigoEmpleado", "Email", "FechaBloqueo", "FechaCreacion", "FechaModificacion", "FechaUltimoAcceso", "HashContrasena", "NombreUsuario", "Nombres", "UsuarioCreacionId", "UsuarioModificacionId" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), true, "Del Sistema", "EMP-0001", "admin@sigec.local", null, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "$2a$11$HWQnvNdj9DO6zb4LwryjIeBCS2T8n2Fq/zF8OvQ5u66naxG6zclAK", "admin", "Administrador", null, null });

            migrationBuilder.InsertData(
                table: "ModelosScoring",
                columns: new[] { "Id", "EsVigente", "Estado", "FechaArchivado", "FechaCreacion", "FechaModificacion", "FechaPublicacion", "Nombre", "Notas", "NumeroVersion", "PuntajeMaximoTotal", "UsuarioCreacionId", "UsuarioModificacionId" },
                values: new object[] { new Guid("20000000-0000-0000-0000-000000000001"), true, 2, null, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Modelo semilla v2 — capacidad de pago", "Reestructuración de \"evaluar la solicitud\" a \"evaluar la capacidad de pago\": 4 grupos (A=35, B=35, C=20, D=10), NoAplica sale del denominador, tramos [inferior, superior).", 2, 100m, new Guid("00000000-0000-0000-0000-000000000001"), null });

            migrationBuilder.InsertData(
                table: "Municipios",
                columns: new[] { "Id", "Activo", "Codigo", "Nombre", "ProvinciaId" },
                values: new object[,]
                {
                    { 1, true, "0101", "Santo Domingo de Guzmán", 1 },
                    { 2, true, "3201", "Santo Domingo Este", 2 },
                    { 3, true, "3202", "Santo Domingo Norte", 2 },
                    { 4, true, "3203", "Santo Domingo Oeste", 2 },
                    { 5, true, "3204", "Boca Chica", 2 },
                    { 6, true, "3205", "Los Alcarrizos", 2 },
                    { 7, true, "2501", "Santiago de los Caballeros", 3 },
                    { 8, true, "2502", "Tamboril", 3 },
                    { 9, true, "2503", "Villa González", 3 },
                    { 10, true, "1301", "La Vega", 4 },
                    { 11, true, "1302", "Jarabacoa", 4 },
                    { 12, true, "1303", "Constanza", 4 },
                    { 13, true, "1801", "Puerto Plata", 5 },
                    { 14, true, "1802", "Sosúa", 5 },
                    { 15, true, "2201", "San Cristóbal", 6 },
                    { 16, true, "2202", "Bajos de Haina", 6 },
                    { 17, true, "1101", "Salvaleón de Higüey", 7 },
                    { 18, true, "1102", "Verón-Punta Cana", 7 },
                    { 19, true, "2401", "San Pedro de Macorís", 8 },
                    { 20, true, "0601", "San Francisco de Macorís", 9 },
                    { 21, true, "0901", "Moca", 10 },
                    { 22, true, "1201", "La Romana", 11 },
                    { 23, true, "0401", "Barahona", 12 }
                });

            migrationBuilder.InsertData(
                table: "PoliticasCredito",
                columns: new[] { "Id", "EsVigente", "FactorDestinoMaximo", "FechaCreacion", "FechaModificacion", "FechaVigenciaDesde", "FechaVigenciaHasta", "MinimoBaseEvaluable", "MontoMaximoSinComite", "NumeroVersion", "PorcentajeMaxComprometible", "PorcentajeMaxEndeudamiento", "UmbralAprobacion", "UsuarioCreacionId", "UsuarioModificacionId", "VigenciaBuroDias" },
                values: new object[] { new Guid("25000000-0000-0000-0000-000000000001"), true, 1.05m, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 70m, 1000000m, 1, 40m, 33m, 60m, new Guid("00000000-0000-0000-0000-000000000001"), null, 30 });

            migrationBuilder.InsertData(
                table: "RolesPermisos",
                columns: new[] { "PermisoId", "RolId", "FechaAsignacion" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 1, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 1, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, 3, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1, 4, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, 4, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "UsuariosRoles",
                columns: new[] { "RolId", "UsuarioId", "FechaAsignacion" },
                values: new object[] { 5, new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "BandasRiesgo",
                columns: new[] { "Id", "Color", "Decision", "ModeloScoringId", "Nombre", "PorcentajeDesde", "PorcentajeHasta" },
                values: new object[,]
                {
                    { new Guid("24000000-0000-0000-0000-000000000001"), "#DC2626", 3, new Guid("20000000-0000-0000-0000-000000000001"), "Alto riesgo", 0m, 60m },
                    { new Guid("24000000-0000-0000-0000-000000000002"), "#F59E0B", 2, new Guid("20000000-0000-0000-0000-000000000001"), "Riesgo moderado", 60m, 80m },
                    { new Guid("24000000-0000-0000-0000-000000000003"), "#16A34A", 1, new Guid("20000000-0000-0000-0000-000000000001"), "Bajo riesgo", 80m, 100m }
                });

            migrationBuilder.InsertData(
                table: "GruposIndicador",
                columns: new[] { "Id", "Descripcion", "Letra", "ModeloScoringId", "Orden", "PuntajeMaximo" },
                values: new object[,]
                {
                    { new Guid("21000000-0000-0000-0000-00000000000a"), "Capacidad de Pago — ¿le da el bolsillo?", "A", new Guid("20000000-0000-0000-0000-000000000001"), 1, 35m },
                    { new Guid("21000000-0000-0000-0000-00000000000b"), "Voluntad de Pago — ¿paga cuando puede?", "B", new Guid("20000000-0000-0000-0000-000000000001"), 2, 35m },
                    { new Guid("21000000-0000-0000-0000-00000000000c"), "Sostenibilidad de Ingresos — ¿el ingreso se mantiene?", "C", new Guid("20000000-0000-0000-0000-000000000001"), 3, 20m },
                    { new Guid("21000000-0000-0000-0000-00000000000d"), "Otros Criterios — juicio del analista y contexto", "D", new Guid("20000000-0000-0000-0000-000000000001"), 4, 10m }
                });

            migrationBuilder.InsertData(
                table: "Sectores",
                columns: new[] { "Id", "Activo", "Codigo", "MunicipioId", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "010101", 1, "Piantini" },
                    { 2, true, "010102", 1, "Naco" },
                    { 3, true, "010103", 1, "Gazcue" },
                    { 4, true, "010104", 1, "Los Ríos" },
                    { 5, true, "010105", 1, "Villa Consuelo" },
                    { 6, true, "320101", 2, "Los Mina" },
                    { 7, true, "320102", 2, "Alma Rosa" },
                    { 8, true, "320103", 2, "San Isidro" },
                    { 9, true, "250101", 7, "Los Jardines" },
                    { 10, true, "250102", 7, "Gurabo" },
                    { 11, true, "250103", 7, "La Otra Banda" },
                    { 12, true, "130101", 10, "Centro Ciudad" },
                    { 13, true, "130102", 10, "Pontón" }
                });

            migrationBuilder.InsertData(
                table: "VariablesScoring",
                columns: new[] { "Id", "Activa", "Codigo", "Descripcion", "GrupoIndicadorId", "ModeloScoringId", "Nombre", "Orden", "OrigenDatoId", "PuntajeMaximo", "ReglaAplicabilidad", "TipoDato", "TipoResolucion", "UnidadNatural" },
                values: new object[,]
                {
                    { new Guid("22000000-0000-0000-0000-000000000001"), true, "CUOTA_INGRESOS", "Cuota mensual del préstamo solicitado sobre el ingreso bruto del grupo. Menor es mejor.", new Guid("21000000-0000-0000-0000-00000000000a"), new Guid("20000000-0000-0000-0000-000000000001"), "Cuota / Ingresos (endeudamiento)", 1, 4, 20m, 1, 1, 1, "% de ingreso" },
                    { new Guid("22000000-0000-0000-0000-000000000002"), true, "EXCEDENTE_INGRESOS_GASTOS", "Proporción del ingreso que queda libre tras los gastos declarados en el expediente.", new Guid("21000000-0000-0000-0000-00000000000a"), new Guid("20000000-0000-0000-0000-000000000001"), "Excedente ingresos vs gastos", 2, 1, 10m, 1, 1, 1, "% de excedente" },
                    { new Guid("22000000-0000-0000-0000-000000000003"), true, "VALOR_INICIAL", "Inicial aportada por el socio sobre el monto solicitado. No aplica en productos sin inicial.", new Guid("21000000-0000-0000-0000-00000000000a"), new Guid("20000000-0000-0000-0000-000000000001"), "Valor de inicial", 3, 4, 5m, 3, 1, 1, "% del monto" },
                    { new Guid("22000000-0000-0000-0000-000000000004"), true, "SCORE_CREDITO", "Score DataCrédito de la persona evaluada.", new Guid("21000000-0000-0000-0000-00000000000b"), new Guid("20000000-0000-0000-0000-000000000001"), "Score de Crédito", 1, 3, 12m, 1, 1, 1, "puntos (150–950)" },
                    { new Guid("22000000-0000-0000-0000-000000000005"), true, "PEOR_CASTIGO_LEGAL", "Máximo del vector de comportamiento en cualquier cuenta del buró.", new Guid("21000000-0000-0000-0000-00000000000b"), new Guid("20000000-0000-0000-0000-000000000001"), "Peor castigo legal", 2, 3, 8m, 1, 2, 1, "código 0–7" },
                    { new Guid("22000000-0000-0000-0000-000000000006"), true, "CUOTAS_ATRASADAS_ACTUALES", "Cuotas en mora vigentes en préstamos internos.", new Guid("21000000-0000-0000-0000-00000000000b"), new Guid("20000000-0000-0000-0000-000000000001"), "Cuotas atrasadas actualmente", 3, 2, 8m, 4, 1, 1, "cuotas" },
                    { new Guid("22000000-0000-0000-0000-000000000007"), true, "ATRASOS_HISTORIAL_EXTERNO_6M", "Cuotas atrasadas históricas reportadas por el buró en los últimos 6 meses.", new Guid("21000000-0000-0000-0000-00000000000b"), new Guid("20000000-0000-0000-0000-000000000001"), "Atrasos en historial externo (6 meses)", 4, 3, 4m, 5, 1, 1, "atrasos" },
                    { new Guid("22000000-0000-0000-0000-000000000008"), true, "ATRASOS_HISTORIAL_INTERNO_6M", "Cuotas atrasadas históricas en préstamos internos, últimos 6 meses.", new Guid("21000000-0000-0000-0000-00000000000b"), new Guid("20000000-0000-0000-0000-000000000001"), "Atrasos en historial interno (6 meses)", 5, 2, 3m, 4, 1, 1, "atrasos" },
                    { new Guid("22000000-0000-0000-0000-000000000009"), true, "SITUACION_LABORAL", "Estabilidad laboral declarada en el expediente.", new Guid("21000000-0000-0000-0000-00000000000c"), new Guid("20000000-0000-0000-0000-000000000001"), "Situación laboral", 1, 1, 10m, 1, 2, 1, "categoría" },
                    { new Guid("22000000-0000-0000-0000-00000000000a"), true, "MESES_EXPERIENCIA_CREDITICIA", "Antigüedad del préstamo o tarjeta más antiguo reportado por el buró.", new Guid("21000000-0000-0000-0000-00000000000c"), new Guid("20000000-0000-0000-0000-000000000001"), "Meses de experiencia crediticia", 2, 3, 5m, 1, 1, 1, "meses" },
                    { new Guid("22000000-0000-0000-0000-00000000000b"), true, "AHORROS", "Ahorro disponible del socio, expresado en cuotas equivalentes del préstamo solicitado.", new Guid("21000000-0000-0000-0000-00000000000c"), new Guid("20000000-0000-0000-0000-000000000001"), "Ahorros (en cuotas del préstamo)", 3, 1, 5m, 1, 1, 1, "cuotas" },
                    { new Guid("22000000-0000-0000-0000-00000000000c"), true, "SCORING_GARANTIA", "Grupo de garantía asignado a la solicitud. No aplica si el producto no exige garantía.", new Guid("21000000-0000-0000-0000-00000000000d"), new Guid("20000000-0000-0000-0000-000000000001"), "Scoring de garantía", 1, 5, 3m, 2, 2, 1, "grupo de garantía" },
                    { new Guid("22000000-0000-0000-0000-00000000000d"), true, "FINALIDAD", "Destino del préstamo elegido por el socio.", new Guid("21000000-0000-0000-0000-00000000000d"), new Guid("20000000-0000-0000-0000-000000000001"), "Finalidad del préstamo", 2, 4, 4m, 1, 2, 1, "destino" },
                    { new Guid("22000000-0000-0000-0000-00000000000e"), true, "CRITERIO_ANALISTA", "La única variable enteramente manual del modelo. Exige justificación escrita cuando se elige CON RESERVAS.", new Guid("21000000-0000-0000-0000-00000000000d"), new Guid("20000000-0000-0000-0000-000000000001"), "Criterio del analista", 3, 4, 3m, 1, 2, 2, "categoría" }
                });

            migrationBuilder.InsertData(
                table: "TramosScoring",
                columns: new[] { "Id", "Etiqueta", "LimiteInferior", "LimiteSuperior", "Orden", "Puntaje", "Tipo", "ValorCategorico", "VariableScoringId" },
                values: new object[,]
                {
                    { new Guid("23000000-0000-0000-0000-000000000001"), "Buena", 0m, 33m, 1, 20m, 1, null, new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("23000000-0000-0000-0000-000000000002"), "Regular", 33m, 40m, 2, 14m, 1, null, new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("23000000-0000-0000-0000-000000000003"), "Bajo", 40m, 50m, 3, 6m, 1, null, new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("23000000-0000-0000-0000-000000000004"), "Deficiente", 50m, null, 4, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("23000000-0000-0000-0000-000000000005"), "Deficiente", -1000m, 5m, 1, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("23000000-0000-0000-0000-000000000006"), "Regular", 5m, 15m, 2, 4m, 1, null, new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("23000000-0000-0000-0000-000000000007"), "Bueno", 15m, 30m, 3, 7m, 1, null, new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("23000000-0000-0000-0000-000000000008"), "Excelente", 30m, null, 4, 10m, 1, null, new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("23000000-0000-0000-0000-000000000009"), "Sin inicial", 0m, 1m, 1, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("23000000-0000-0000-0000-00000000000a"), "Bajo", 1m, 10m, 2, 1m, 1, null, new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("23000000-0000-0000-0000-00000000000b"), "Bueno", 10m, 20m, 3, 3m, 1, null, new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("23000000-0000-0000-0000-00000000000c"), "Excelente", 20m, null, 4, 5m, 1, null, new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("23000000-0000-0000-0000-00000000000d"), "Riesgo muy alto", 150m, 450m, 1, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000004") },
                    { new Guid("23000000-0000-0000-0000-00000000000e"), "Riesgo alto", 450m, 600m, 2, 3m, 1, null, new Guid("22000000-0000-0000-0000-000000000004") },
                    { new Guid("23000000-0000-0000-0000-00000000000f"), "Riesgo medio", 600m, 700m, 3, 6m, 1, null, new Guid("22000000-0000-0000-0000-000000000004") },
                    { new Guid("23000000-0000-0000-0000-000000000010"), "Riesgo bajo", 700m, 800m, 4, 9m, 1, null, new Guid("22000000-0000-0000-0000-000000000004") },
                    { new Guid("23000000-0000-0000-0000-000000000011"), "Riesgo muy bajo", 800m, null, 5, 12m, 1, null, new Guid("22000000-0000-0000-0000-000000000004") },
                    { new Guid("23000000-0000-0000-0000-000000000012"), "Al día", null, null, 1, 8m, 2, "0", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-000000000013"), "30 días", null, null, 2, 6m, 2, "1", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-000000000014"), "60 días", null, null, 3, 4m, 2, "2", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-000000000015"), "90 días", null, null, 4, 2m, 2, "3", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-000000000016"), "120 días o más", null, null, 5, 0m, 2, "4", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-000000000017"), "120 días o más", null, null, 6, 0m, 2, "5", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-000000000018"), "120 días o más", null, null, 7, 0m, 2, "6", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-000000000019"), "Castigada", null, null, 8, 0m, 2, "7", new Guid("22000000-0000-0000-0000-000000000005") },
                    { new Guid("23000000-0000-0000-0000-00000000001a"), "Ninguna", 0m, 1m, 1, 8m, 1, null, new Guid("22000000-0000-0000-0000-000000000006") },
                    { new Guid("23000000-0000-0000-0000-00000000001b"), "Una", 1m, 2m, 2, 5m, 1, null, new Guid("22000000-0000-0000-0000-000000000006") },
                    { new Guid("23000000-0000-0000-0000-00000000001c"), "Dos", 2m, 3m, 3, 2m, 1, null, new Guid("22000000-0000-0000-0000-000000000006") },
                    { new Guid("23000000-0000-0000-0000-00000000001d"), "Tres o más", 3m, null, 4, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000006") },
                    { new Guid("23000000-0000-0000-0000-00000000001e"), "Ninguno", 0m, 1m, 1, 4m, 1, null, new Guid("22000000-0000-0000-0000-000000000007") },
                    { new Guid("23000000-0000-0000-0000-00000000001f"), "Uno", 1m, 2m, 2, 2m, 1, null, new Guid("22000000-0000-0000-0000-000000000007") },
                    { new Guid("23000000-0000-0000-0000-000000000020"), "Dos o más", 2m, null, 3, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000007") },
                    { new Guid("23000000-0000-0000-0000-000000000021"), "Ninguno", 0m, 1m, 1, 3m, 1, null, new Guid("22000000-0000-0000-0000-000000000008") },
                    { new Guid("23000000-0000-0000-0000-000000000022"), "Uno", 1m, 2m, 2, 1m, 1, null, new Guid("22000000-0000-0000-0000-000000000008") },
                    { new Guid("23000000-0000-0000-0000-000000000023"), "Dos o más", 2m, null, 3, 0m, 1, null, new Guid("22000000-0000-0000-0000-000000000008") },
                    { new Guid("23000000-0000-0000-0000-000000000024"), "Estable: 2 o más años en la misma empresa", null, null, 1, 10m, 2, "ESTABLE", new Guid("22000000-0000-0000-0000-000000000009") },
                    { new Guid("23000000-0000-0000-0000-000000000025"), "Regular: menos de 2 años laborando", null, null, 2, 6m, 2, "REGULAR", new Guid("22000000-0000-0000-0000-000000000009") },
                    { new Guid("23000000-0000-0000-0000-000000000026"), "Deficiente: ingresos esporádicos, no está laborando", null, null, 3, 0m, 2, "DEFICIENTE", new Guid("22000000-0000-0000-0000-000000000009") },
                    { new Guid("23000000-0000-0000-0000-000000000027"), "Menos de 1 año", 0m, 12m, 1, 0m, 1, null, new Guid("22000000-0000-0000-0000-00000000000a") },
                    { new Guid("23000000-0000-0000-0000-000000000028"), "1 a 2 años", 12m, 24m, 2, 1m, 1, null, new Guid("22000000-0000-0000-0000-00000000000a") },
                    { new Guid("23000000-0000-0000-0000-000000000029"), "2 a 4 años", 24m, 48m, 3, 3m, 1, null, new Guid("22000000-0000-0000-0000-00000000000a") },
                    { new Guid("23000000-0000-0000-0000-00000000002a"), "4 años o más", 48m, null, 4, 5m, 1, null, new Guid("22000000-0000-0000-0000-00000000000a") },
                    { new Guid("23000000-0000-0000-0000-00000000002b"), "Sin ahorro", 0m, 1m, 1, 0m, 1, null, new Guid("22000000-0000-0000-0000-00000000000b") },
                    { new Guid("23000000-0000-0000-0000-00000000002c"), "Una cuota", 1m, 2m, 2, 1m, 1, null, new Guid("22000000-0000-0000-0000-00000000000b") },
                    { new Guid("23000000-0000-0000-0000-00000000002d"), "Dos cuotas", 2m, 3m, 3, 3m, 1, null, new Guid("22000000-0000-0000-0000-00000000000b") },
                    { new Guid("23000000-0000-0000-0000-00000000002e"), "Tres cuotas o más", 3m, null, 4, 5m, 1, null, new Guid("22000000-0000-0000-0000-00000000000b") },
                    { new Guid("23000000-0000-0000-0000-00000000002f"), "Bienes raíces", null, null, 1, 3m, 2, "BIENES_RAICES", new Guid("22000000-0000-0000-0000-00000000000c") },
                    { new Guid("23000000-0000-0000-0000-000000000030"), "Depósito pignorado", null, null, 2, 3m, 2, "DEPOSITO_PIGNORADO", new Guid("22000000-0000-0000-0000-00000000000c") },
                    { new Guid("23000000-0000-0000-0000-000000000031"), "Vehículos", null, null, 3, 2m, 2, "VEHICULOS", new Guid("22000000-0000-0000-0000-00000000000c") },
                    { new Guid("23000000-0000-0000-0000-000000000032"), "Otras garantías prendarias", null, null, 4, 1m, 2, "OTRAS", new Guid("22000000-0000-0000-0000-00000000000c") },
                    { new Guid("23000000-0000-0000-0000-000000000033"), "Consolidación de deudas", null, null, 1, 4m, 2, "CONSOLIDACION", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-000000000034"), "Adquisición de solar / terreno", null, null, 2, 4m, 2, "SOLAR", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-000000000035"), "Adquisición de vivienda", null, null, 3, 4m, 2, "VIVIENDA", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-000000000036"), "Remodelación / mejora", null, null, 4, 3m, 2, "REMODELACION", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-000000000037"), "Negocio / capital de trabajo", null, null, 5, 3m, 2, "NEGOCIO", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-000000000038"), "Educación", null, null, 6, 3m, 2, "EDUCACION", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-000000000039"), "Salud / emergencia", null, null, 7, 3m, 2, "SALUD", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-00000000003a"), "Vehículo", null, null, 8, 2m, 2, "VEHICULO", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-00000000003b"), "Consumo / gastos personales", null, null, 9, 1m, 2, "CONSUMO", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-00000000003c"), "Viaje / vacaciones", null, null, 10, 0m, 2, "VIAJE", new Guid("22000000-0000-0000-0000-00000000000d") },
                    { new Guid("23000000-0000-0000-0000-00000000003d"), "Favorable: referencias verificadas, sin observaciones", null, null, 1, 3m, 2, "FAVORABLE", new Guid("22000000-0000-0000-0000-00000000000e") },
                    { new Guid("23000000-0000-0000-0000-00000000003e"), "Neutro: sin elementos a favor ni en contra", null, null, 2, 2m, 2, "NEUTRO", new Guid("22000000-0000-0000-0000-00000000000e") },
                    { new Guid("23000000-0000-0000-0000-00000000003f"), "Con reservas: hay una observación que el analista quiere dejar constando", null, null, 3, 0m, 2, "CON_RESERVAS", new Guid("22000000-0000-0000-0000-00000000000e") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Acreedores",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "BandasRiesgo",
                keyColumn: "Id",
                keyValue: new Guid("24000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "BandasRiesgo",
                keyColumn: "Id",
                keyValue: new Guid("24000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "BandasRiesgo",
                keyColumn: "Id",
                keyValue: new Guid("24000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ClasificacionesPrestamo",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DestinosCredito",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "GruposGarantia",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "GruposGarantia",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "GruposGarantia",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "GruposGarantia",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Monedas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Monedas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "PoliticasCredito",
                keyColumn: "Id",
                keyValue: new Guid("25000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 6, 1 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 6, 2 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 7, 3 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 3, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 4, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 6, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 7, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 8, 5 });

            migrationBuilder.DeleteData(
                table: "RolesPermisos",
                keyColumns: new[] { "PermisoId", "RolId" },
                keyValues: new object[] { 9, 5 });

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "SituacionesLaborales",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SituacionesLaborales",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SituacionesLaborales",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TiposDocumento",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TiposGarantia",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TiposGarantia",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TiposGarantia",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TiposGarantia",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TiposProducto",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TiposRelacionado",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TiposRelacionado",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TiposRelacionado",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TiposRelacionado",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TiposRelacionado",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000000a"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000000b"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000000c"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000000d"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000000e"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000000f"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000017"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000018"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000019"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000001a"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000001b"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000001c"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000001d"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000001e"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000001f"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000020"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000022"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000023"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000024"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000025"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000026"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000027"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000028"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000029"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000002a"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000002b"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000002c"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000002d"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000002e"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000002f"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000030"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000031"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000032"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000033"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000034"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000035"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000036"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000037"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000038"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-000000000039"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000003a"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000003b"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000003c"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000003d"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000003e"));

            migrationBuilder.DeleteData(
                table: "TramosScoring",
                keyColumn: "Id",
                keyValue: new Guid("23000000-0000-0000-0000-00000000003f"));

            migrationBuilder.DeleteData(
                table: "UsuariosRoles",
                keyColumns: new[] { "RolId", "UsuarioId" },
                keyValues: new object[] { 5, new Guid("00000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Municipios",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Permisos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-00000000000a"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-00000000000b"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-00000000000c"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-00000000000d"));

            migrationBuilder.DeleteData(
                table: "VariablesScoring",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-00000000000e"));

            migrationBuilder.DeleteData(
                table: "GruposIndicador",
                keyColumn: "Id",
                keyValue: new Guid("21000000-0000-0000-0000-00000000000a"));

            migrationBuilder.DeleteData(
                table: "GruposIndicador",
                keyColumn: "Id",
                keyValue: new Guid("21000000-0000-0000-0000-00000000000b"));

            migrationBuilder.DeleteData(
                table: "GruposIndicador",
                keyColumn: "Id",
                keyValue: new Guid("21000000-0000-0000-0000-00000000000c"));

            migrationBuilder.DeleteData(
                table: "GruposIndicador",
                keyColumn: "Id",
                keyValue: new Guid("21000000-0000-0000-0000-00000000000d"));

            migrationBuilder.DeleteData(
                table: "OrigenesDato",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrigenesDato",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrigenesDato",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrigenesDato",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrigenesDato",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Provincias",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ModelosScoring",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));
        }
    }
}
