/* ============================================================================
   SIGEC — Sistema Integral de Gestión de Créditos
   Script de creación de base de datos — Modelo de datos completo (Tarea 4)
   ============================================================================
   Uso: abrir en SQL Server Management Studio (SSMS), ejecutar completo,
   y luego usar "Database Diagrams" (clic derecho sobre la carpeta
   "Database Diagrams" del árbol de la base de datos → New Database Diagram
   → seleccionar todas las tablas) para generar el diagrama ER automáticamente.

   Nota: las tablas Clientes, ActividadesEconomicas y EmpresasParticipacion
   ya existen realmente en la base SIGEC_DB (creadas por migraciones de
   Entity Framework Core). Este script las reproduce fielmente (mismos
   nombres, tipos y tamaños de columna) junto con el resto de las tablas
   del modelo objetivo (Solicitudes, Préstamos, Scoring, etc.), que hoy
   viven como prototipo en el frontend y aún no tienen backend real.
   Se recomienda ejecutar este script en una base NUEVA (ej. SIGEC_DIAGRAMA)
   dedicada solo a generar el diagrama para el documento, sin tocar la
   base de datos real de desarrollo.
   ============================================================================ */

-- Descomentar si se quiere crear una base nueva dedicada al diagrama:
-- CREATE DATABASE SIGEC_DIAGRAMA;
-- GO
-- USE SIGEC_DIAGRAMA;
-- GO

/* ============================================================================
   Limpieza (permite re-ejecutar el script sin errores) — orden inverso
   a las dependencias de llave foránea.
   ============================================================================ */
IF OBJECT_ID('dbo.Documentos', 'U') IS NOT NULL DROP TABLE dbo.Documentos;
IF OBJECT_ID('dbo.DetallesEvaluacion', 'U') IS NOT NULL DROP TABLE dbo.DetallesEvaluacion;
IF OBJECT_ID('dbo.EvaluacionesCapacidadPago', 'U') IS NOT NULL DROP TABLE dbo.EvaluacionesCapacidadPago;
IF OBJECT_ID('dbo.NotasPrestamo', 'U') IS NOT NULL DROP TABLE dbo.NotasPrestamo;
IF OBJECT_ID('dbo.Pagos', 'U') IS NOT NULL DROP TABLE dbo.Pagos;
IF OBJECT_ID('dbo.Cuotas', 'U') IS NOT NULL DROP TABLE dbo.Cuotas;
IF OBJECT_ID('dbo.Codeudores', 'U') IS NOT NULL DROP TABLE dbo.Codeudores;
IF OBJECT_ID('dbo.Garantias', 'U') IS NOT NULL DROP TABLE dbo.Garantias;
IF OBJECT_ID('dbo.Prestamos', 'U') IS NOT NULL DROP TABLE dbo.Prestamos;
IF OBJECT_ID('dbo.Solicitudes', 'U') IS NOT NULL DROP TABLE dbo.Solicitudes;
IF OBJECT_ID('dbo.TramosScoring', 'U') IS NOT NULL DROP TABLE dbo.TramosScoring;
IF OBJECT_ID('dbo.BandasRiesgo', 'U') IS NOT NULL DROP TABLE dbo.BandasRiesgo;
IF OBJECT_ID('dbo.VariablesScoring', 'U') IS NOT NULL DROP TABLE dbo.VariablesScoring;
IF OBJECT_ID('dbo.ModelosScoring', 'U') IS NOT NULL DROP TABLE dbo.ModelosScoring;
IF OBJECT_ID('dbo.EmpresasParticipacion', 'U') IS NOT NULL DROP TABLE dbo.EmpresasParticipacion;
IF OBJECT_ID('dbo.ActividadesEconomicas', 'U') IS NOT NULL DROP TABLE dbo.ActividadesEconomicas;
IF OBJECT_ID('dbo.Clientes', 'U') IS NOT NULL DROP TABLE dbo.Clientes;
GO

/* ============================================================================
   1. CLIENTES  (real — expediente troncal del cliente, KYC)
   ============================================================================ */
CREATE TABLE dbo.Clientes (
    Id                  UNIQUEIDENTIFIER   NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY DEFAULT NEWID(),

    -- Identidad
    TipoDocumento       INT                NOT NULL, -- enum: 1=Cedula, 2=Pasaporte
    NumeroDocumento     VARCHAR(20)        NOT NULL,
    Nombres             VARCHAR(150)       NOT NULL,
    Apellidos           VARCHAR(150)       NOT NULL,
    FechaNacimiento     DATE               NOT NULL,
    Sexo                INT                NOT NULL, -- enum: 1=Masculino, 2=Femenino
    Nacionalidad        VARCHAR(80)        NOT NULL DEFAULT 'Dominicana',
    EstadoCivil         INT                NOT NULL, -- enum: 1=Soltero,2=Casado,3=UnionLibre,4=Divorciado,5=Viudo

    -- Contacto
    Telefono            VARCHAR(20)        NOT NULL,
    TelefonoAlterno     VARCHAR(20)        NULL,
    Email                VARCHAR(150)       NULL,

    -- Localización
    Provincia           VARCHAR(80)        NOT NULL,
    Municipio           VARCHAR(80)        NOT NULL,
    Sector               VARCHAR(80)        NULL,
    Direccion            VARCHAR(250)       NOT NULL,

    -- Cónyuge (inline 1:1 — solo aplica si EstadoCivil es Casado/UnionLibre)
    ConyugeNombres      VARCHAR(150)       NULL,
    ConyugeApellidos    VARCHAR(150)       NULL,
    ConyugeDocumento    VARCHAR(20)        NULL,
    ConyugeTelefono     VARCHAR(20)        NULL,
    ConyugeOcupacion    VARCHAR(150)       NULL,

    -- Estado administrativo
    Estado               INT                NOT NULL DEFAULT 1, -- enum: 1=Activo,2=Inactivo,3=Vetado
    FechaRegistro        DATETIME2          NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT UQ_Clientes_NumeroDocumento UNIQUE (NumeroDocumento)
);
GO

/* ============================================================================
   2. ACTIVIDADES ECONOMICAS  (real — snapshot socioeconómico 1:1, alimenta scoring)
   ============================================================================ */
CREATE TABLE dbo.ActividadesEconomicas (
    Id                          UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_ActividadesEconomicas PRIMARY KEY DEFAULT NEWID(),
    ClienteId                   UNIQUEIDENTIFIER  NOT NULL,

    SituacionLaboral            INT               NOT NULL, -- enum: 1=Empleado,2=Independiente,3=Desempleado,4=Jubilado,5=Estudiante

    -- Aplica si SituacionLaboral == Empleado
    NombreEmpresaEmpleador      VARCHAR(150)      NULL,
    CargoOcupacion               VARCHAR(100)      NULL,
    TiempoLaborandoMeses         INT               NULL,
    TelefonoEmpleador            VARCHAR(20)       NULL,

    -- Aplica si SituacionLaboral == Independiente
    NombreNegocioPropio          VARCHAR(150)      NULL,
    TipoNegocio                  VARCHAR(100)      NULL,
    TiempoNegocioMeses           INT               NULL,

    -- Capacidad de pago (comunes a toda situación laboral)
    IngresoMensual                DECIMAL(14,2)     NOT NULL,
    OtrosIngresosMensuales        DECIMAL(14,2)     NOT NULL DEFAULT 0,
    GastosMensualesEstimados      DECIMAL(14,2)     NOT NULL DEFAULT 0,
    TieneAhorros                  BIT               NOT NULL DEFAULT 0,
    MontoAhorros                  DECIMAL(14,2)     NULL,
    RecibeRemesas                 BIT               NOT NULL DEFAULT 0,
    MontoRemesasMensual           DECIMAL(14,2)     NULL,
    CantidadDependientes          INT               NOT NULL DEFAULT 0,

    CONSTRAINT FK_ActividadesEconomicas_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id) ON DELETE CASCADE,
    CONSTRAINT UQ_ActividadesEconomicas_ClienteId UNIQUE (ClienteId)
);
GO

/* ============================================================================
   3. EMPRESAS PARTICIPACION  (real — empresas en las que el cliente participa, 1:N)
   ============================================================================ */
CREATE TABLE dbo.EmpresasParticipacion (
    Id                       UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_EmpresasParticipacion PRIMARY KEY DEFAULT NEWID(),
    ClienteId                UNIQUEIDENTIFIER  NOT NULL,

    NombreEmpresa            VARCHAR(150)      NOT NULL,
    Rnc                       VARCHAR(20)       NULL,
    TipoRelacion              INT               NOT NULL, -- enum: 1=Propietario,2=Socio,3=Accionista,4=Representante
    PorcentajeParticipacion   DECIMAL(5,2)      NULL,
    ActividadEmpresa          VARCHAR(150)      NULL,

    CONSTRAINT FK_EmpresasParticipacion_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id) ON DELETE CASCADE
);
GO

/* ============================================================================
   4. MODELOS SCORING  (versión congelada y auditable del motor de scoring)
   ============================================================================ */
CREATE TABLE dbo.ModelosScoring (
    NumeroVersion    INT               NOT NULL CONSTRAINT PK_ModelosScoring PRIMARY KEY,
    AnalistaCodigo   VARCHAR(30)       NOT NULL,
    Descripcion      VARCHAR(300)      NULL,
    FechaCreacion    DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    Vigente          BIT               NOT NULL DEFAULT 0
);
GO

/* ============================================================================
   5. VARIABLES SCORING  (variable evaluable del modelo — peso, grupo, campo fuente)
   ============================================================================ */
CREATE TABLE dbo.VariablesScoring (
    Id               UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_VariablesScoring PRIMARY KEY DEFAULT NEWID(),
    NumeroVersion    INT               NOT NULL,

    Codigo           VARCHAR(50)       NOT NULL,
    Nombre           VARCHAR(150)      NOT NULL,
    Grupo            INT               NOT NULL, -- enum: 1=Financieras,2=Operacion,3=Referencias,4=Personales
    PuntajeMaximo    INT               NOT NULL,
    Obligatoria      BIT               NOT NULL DEFAULT 0,
    Activa           BIT               NOT NULL DEFAULT 1,
    Orden            INT               NOT NULL DEFAULT 0,
    CampoFuente      VARCHAR(50)       NULL, -- catálogo cerrado (ver CAMPOS_FUENTE); NULL = variable manual

    CONSTRAINT FK_VariablesScoring_ModelosScoring FOREIGN KEY (NumeroVersion)
        REFERENCES dbo.ModelosScoring (NumeroVersion) ON DELETE CASCADE
);
GO

/* ============================================================================
   6. TRAMOS SCORING  (rango numérico o valor categórico + puntaje, por variable)
   ============================================================================ */
CREATE TABLE dbo.TramosScoring (
    Id            UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_TramosScoring PRIMARY KEY DEFAULT NEWID(),
    VariableId    UNIQUEIDENTIFIER  NOT NULL,

    Tipo          INT               NOT NULL, -- enum: 1=Rango, 2=Categorico
    Desde         DECIMAL(14,2)     NULL,      -- aplica si Tipo = Rango
    Hasta         DECIMAL(14,2)     NULL,      -- aplica si Tipo = Rango
    Valor         VARCHAR(100)      NULL,      -- aplica si Tipo = Categorico (código o texto libre si es manual)
    Puntaje       INT               NOT NULL,

    CONSTRAINT FK_TramosScoring_VariablesScoring FOREIGN KEY (VariableId)
        REFERENCES dbo.VariablesScoring (Id) ON DELETE CASCADE
);
GO

/* ============================================================================
   7. BANDAS RIESGO  (rango de puntaje total → decisión)
   ============================================================================ */
CREATE TABLE dbo.BandasRiesgo (
    Id               UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_BandasRiesgo PRIMARY KEY DEFAULT NEWID(),
    NumeroVersion    INT               NOT NULL,

    Nombre           VARCHAR(100)      NOT NULL,
    PuntajeMinimo    INT               NOT NULL,
    PuntajeMaximo    INT               NOT NULL,
    Decision         INT               NOT NULL, -- enum: 1=AprobacionAutomatica,2=AprobacionCondicionada,3=RevisionManualObligatoria

    CONSTRAINT FK_BandasRiesgo_ModelosScoring FOREIGN KEY (NumeroVersion)
        REFERENCES dbo.ModelosScoring (NumeroVersion) ON DELETE CASCADE
);
GO

/* ============================================================================
   8. SOLICITUDES  (condiciones solicitadas y aprobadas de una solicitud de crédito)
   ============================================================================ */
CREATE TABLE dbo.Solicitudes (
    Id                            UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Solicitudes PRIMARY KEY DEFAULT NEWID(),
    ClienteId                     UNIQUEIDENTIFIER  NOT NULL,

    NumeroSolicitud               VARCHAR(20)       NOT NULL,
    FechaSolicitud                DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    Estado                        INT               NOT NULL, -- enum: 1=Creada,2=EnProceso,3=EnEspera,4=Aceptada,5=Rechazada,6=Desembolsada,7=Temporal

    Producto                      INT               NOT NULL, -- enum TipoProductoCredito
    Proposito                     VARCHAR(300)      NULL,

    -- Condiciones solicitadas por el cliente
    MontoSolicitado                DECIMAL(14,2)     NOT NULL,
    PlazoSolicitadoMeses           INT               NOT NULL,
    ModalidadPagoSolicitada        INT               NOT NULL, -- enum: 1=Semanal,2=Quincenal,3=Mensual
    TasaInteresSolicitada          DECIMAL(5,2)      NULL,
    IncluyeSeguroSolicitado        BIT               NOT NULL DEFAULT 0,
    DescuentoSolicitado             DECIMAL(14,2)     NULL,
    FechaInicioDeseada              DATE              NULL,
    NotasAdicionales                 VARCHAR(500)      NULL,
    ClasificacionPrestamo            VARCHAR(50)       NULL, -- catálogo placeholder

    -- Condiciones aprobadas por el banco
    MontoAprobado                    DECIMAL(14,2)     NULL,
    PlazoAprobadoMeses                INT               NULL,
    TasaInteresAnual                  DECIMAL(5,2)      NULL,
    TasaMoratoria                     DECIMAL(5,2)      NULL,
    DiasGracia                        INT               NULL,
    ModalidadPagoAprobada             INT               NULL,
    TipoSeguro                        VARCHAR(80)       NULL,
    EmpresaSeguro                     VARCHAR(80)       NULL,
    MontoSeguro                       DECIMAL(14,2)     NULL,
    Descuentos                        DECIMAL(14,2)     NULL,
    TasaPreferencialAplicada          BIT               NOT NULL DEFAULT 0,
    DiaPago                           INT               NULL,
    PrimeraCuotaMesDesembolso         BIT               NOT NULL DEFAULT 0,
    MontoInteresAdelantado             DECIMAL(14,2)     NULL,
    TratamientoInteresAdelantado        INT               NULL, -- enum: 1=Amortizar,2=Cobrar,3=CrearCargo,4=DistribuirOtrosCargos
    ComisionPorcentaje                  DECIMAL(5,2)      NULL,
    TipoCalculoInteres                  INT               NULL, -- enum: 1=SaldoInsoluto,2=MontoFijo
    TipoAcuerdoPago                     INT               NULL, -- enum: 1=CuotasFijas,2=CuotaVariable,3=SoloInteres
    TipoCalculoMora                     INT               NULL, -- enum: 1=Geometrico,2=Fijo,3=Simple
    FechaInicioAprobada                  DATE              NULL,

    MotivoRechazo                        VARCHAR(500)      NULL,
    FechaDecision                        DATETIME2         NULL,

    CONSTRAINT FK_Solicitudes_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id),
    CONSTRAINT UQ_Solicitudes_NumeroSolicitud UNIQUE (NumeroSolicitud)
);
GO

/* ============================================================================
   9. PRESTAMOS  (nace en el Desembolso — fija los términos definitivos)
   ============================================================================ */
CREATE TABLE dbo.Prestamos (
    Id                            UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Prestamos PRIMARY KEY DEFAULT NEWID(),
    SolicitudId                   UNIQUEIDENTIFIER  NOT NULL,
    ClienteId                     UNIQUEIDENTIFIER  NOT NULL,

    NumeroPrestamo                 VARCHAR(20)       NOT NULL,

    MontoDesembolsado              DECIMAL(14,2)     NOT NULL,
    MontoNetoDesembolsado           DECIMAL(14,2)     NOT NULL,
    TasaInteresAnual                DECIMAL(5,2)      NOT NULL,
    TasaMoratoria                   DECIMAL(5,2)      NOT NULL,
    PlazoCuotas                     INT               NOT NULL,
    ModalidadPago                   INT               NOT NULL,
    DiasGracia                      INT               NOT NULL DEFAULT 0,
    TipoSeguro                      VARCHAR(80)       NULL,
    EmpresaSeguro                   VARCHAR(80)       NULL,
    MontoSeguro                     DECIMAL(14,2)     NULL,
    Descuentos                      DECIMAL(14,2)     NOT NULL DEFAULT 0,
    TasaPreferencialAplicada        BIT               NOT NULL DEFAULT 0,
    DiaPago                         INT               NULL,
    PrimeraCuotaMesDesembolso       BIT               NOT NULL DEFAULT 0,
    MontoInteresAdelantado           DECIMAL(14,2)     NULL,
    TratamientoInteresAdelantado     INT               NULL,
    ComisionPorcentaje                DECIMAL(5,2)      NULL,
    TipoCalculoInteres                INT               NULL,
    TipoAcuerdoPago                   INT               NULL,
    TipoCalculoMora                   INT               NULL,

    FechaDesembolso                    DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    MetodoDesembolso                   INT               NOT NULL, -- enum: 1=TransferenciaBancaria,2=Cheque,3=Efectivo
    CuentaDestino                      VARCHAR(50)       NULL,

    Estado                              INT               NOT NULL DEFAULT 1, -- enum: 1=Vigente,2=Cancelado,3=Atrasado,4=Castigado

    CONSTRAINT FK_Prestamos_Solicitudes FOREIGN KEY (SolicitudId)
        REFERENCES dbo.Solicitudes (Id),
    CONSTRAINT FK_Prestamos_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id),
    CONSTRAINT UQ_Prestamos_SolicitudId UNIQUE (SolicitudId),
    CONSTRAINT UQ_Prestamos_NumeroPrestamo UNIQUE (NumeroPrestamo)
);
GO

/* ============================================================================
   10. GARANTIAS  (colateral — hipotecaria, prendaria, otra)
   ============================================================================ */
CREATE TABLE dbo.Garantias (
    Id                      UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Garantias PRIMARY KEY DEFAULT NEWID(),
    SolicitudId              UNIQUEIDENTIFIER  NOT NULL,
    PrestamoId                UNIQUEIDENTIFIER  NULL, -- se enlaza al desembolsar (garantía heredada de la solicitud)

    Tipo                       INT               NOT NULL, -- enum: 1=Hipotecaria,2=Prendaria,3=Otra
    Descripcion                 VARCHAR(300)      NOT NULL,
    ValorTasado                  DECIMAL(14,2)     NOT NULL,
    UbicacionOMatricula           VARCHAR(150)      NULL,
    Estado                        INT               NOT NULL DEFAULT 1, -- enum: 1=Activa,2=Liberada

    CONSTRAINT FK_Garantias_Solicitudes FOREIGN KEY (SolicitudId)
        REFERENCES dbo.Solicitudes (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Garantias_Prestamos FOREIGN KEY (PrestamoId)
        REFERENCES dbo.Prestamos (Id)
);
GO

/* ============================================================================
   11. CODEUDORES  (codeudor, fiador o aval que respalda la solicitud)
   ============================================================================ */
CREATE TABLE dbo.Codeudores (
    Id                          UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Codeudores PRIMARY KEY DEFAULT NEWID(),
    SolicitudId                  UNIQUEIDENTIFIER  NOT NULL,
    PrestamoId                    UNIQUEIDENTIFIER  NULL, -- se enlaza al desembolsar (codeudor heredado de la solicitud)
    ClienteId                     UNIQUEIDENTIFIER  NULL, -- opcional: vincula a un Cliente ya registrado

    Tipo                            INT               NOT NULL, -- enum: 1=Codeudor,2=Fiador,3=Aval
    Nombres                          VARCHAR(150)      NOT NULL,
    Apellidos                        VARCHAR(150)      NOT NULL,
    Documento                         VARCHAR(20)       NOT NULL,
    Telefono                          VARCHAR(20)       NOT NULL,
    RelacionConSolicitante              VARCHAR(100)      NULL,
    IngresoMensual                       DECIMAL(14,2)     NULL,

    CONSTRAINT FK_Codeudores_Solicitudes FOREIGN KEY (SolicitudId)
        REFERENCES dbo.Solicitudes (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Codeudores_Prestamos FOREIGN KEY (PrestamoId)
        REFERENCES dbo.Prestamos (Id),
    CONSTRAINT FK_Codeudores_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id)
);
GO

/* ============================================================================
   12. CUOTAS  (tabla de amortización del préstamo)
   ============================================================================ */
CREATE TABLE dbo.Cuotas (
    Id                  UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Cuotas PRIMARY KEY DEFAULT NEWID(),
    PrestamoId           UNIQUEIDENTIFIER  NOT NULL,

    Numero                INT               NOT NULL,
    FechaVencimiento       DATE              NOT NULL,
    Capital                 DECIMAL(14,2)     NOT NULL,
    Interes                  DECIMAL(14,2)     NOT NULL,
    CuotaTotal                DECIMAL(14,2)     NOT NULL,
    SaldoPendiente              DECIMAL(14,2)     NOT NULL,
    Estado                       INT               NOT NULL DEFAULT 1, -- enum: 1=Pendiente,2=Pagada,3=Atrasada

    CONSTRAINT FK_Cuotas_Prestamos FOREIGN KEY (PrestamoId)
        REFERENCES dbo.Prestamos (Id) ON DELETE CASCADE,
    CONSTRAINT UQ_Cuotas_Prestamo_Numero UNIQUE (PrestamoId, Numero)
);
GO

/* ============================================================================
   13. PAGOS  (cobros aplicados a cuotas específicas)
   ============================================================================ */
CREATE TABLE dbo.Pagos (
    Id              UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Pagos PRIMARY KEY DEFAULT NEWID(),
    PrestamoId       UNIQUEIDENTIFIER  NOT NULL,

    Fecha             DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    Monto              DECIMAL(14,2)     NOT NULL,
    MetodoPago          INT               NOT NULL, -- enum: 1=Efectivo,2=Transferencia,3=Cheque,4=TarjetaDebito,5=Descuento
    Referencia            VARCHAR(80)       NULL,

    CONSTRAINT FK_Pagos_Prestamos FOREIGN KEY (PrestamoId)
        REFERENCES dbo.Prestamos (Id) ON DELETE CASCADE
);
GO

-- Cuotas afectadas por un pago (relación N:N Pagos-Cuotas)
CREATE TABLE dbo.PagosCuotas (
    PagoId    UNIQUEIDENTIFIER  NOT NULL,
    CuotaId    UNIQUEIDENTIFIER  NOT NULL,

    CONSTRAINT PK_PagosCuotas PRIMARY KEY (PagoId, CuotaId),
    CONSTRAINT FK_PagosCuotas_Pagos FOREIGN KEY (PagoId)
        REFERENCES dbo.Pagos (Id) ON DELETE CASCADE,
    CONSTRAINT FK_PagosCuotas_Cuotas FOREIGN KEY (CuotaId)
        REFERENCES dbo.Cuotas (Id)
);
GO

/* ============================================================================
   14. NOTAS PRESTAMO  (nota de débito, nota de crédito, abono/anticipo)
   ============================================================================ */
CREATE TABLE dbo.NotasPrestamo (
    Id            UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_NotasPrestamo PRIMARY KEY DEFAULT NEWID(),
    PrestamoId     UNIQUEIDENTIFIER  NOT NULL,

    Tipo            INT               NOT NULL, -- enum: 1=NotaDebito,2=NotaCredito,3=Abono
    Fecha             DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    Monto              DECIMAL(14,2)     NOT NULL,
    Concepto             VARCHAR(200)      NOT NULL,
    Referencia            VARCHAR(80)       NULL,

    CONSTRAINT FK_NotasPrestamo_Prestamos FOREIGN KEY (PrestamoId)
        REFERENCES dbo.Prestamos (Id) ON DELETE CASCADE
);
GO

/* ============================================================================
   15. EVALUACIONES CAPACIDAD PAGO  (resultado del motor de scoring por solicitud)
   ============================================================================ */
CREATE TABLE dbo.EvaluacionesCapacidadPago (
    Id                    UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_EvaluacionesCapacidadPago PRIMARY KEY DEFAULT NEWID(),
    SolicitudId            UNIQUEIDENTIFIER  NOT NULL,
    NumeroVersion            INT               NOT NULL,
    BandaId                   UNIQUEIDENTIFIER  NOT NULL,

    NumeroEvaluacion            VARCHAR(20)       NOT NULL,
    AnalistaCodigo                VARCHAR(30)       NOT NULL,
    Fecha                          DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    PuntajeTotal                     INT               NOT NULL,
    DecisionPreliminar                 INT               NOT NULL, -- enum DecisionBanda
    DecisionFinal                        INT               NOT NULL DEFAULT 1, -- enum: 1=Pendiente,2=Aprobada,3=Rechazada
    Observaciones                         VARCHAR(500)      NULL,

    CONSTRAINT FK_EvaluacionesCapacidadPago_Solicitudes FOREIGN KEY (SolicitudId)
        REFERENCES dbo.Solicitudes (Id) ON DELETE CASCADE,
    CONSTRAINT FK_EvaluacionesCapacidadPago_ModelosScoring FOREIGN KEY (NumeroVersion)
        REFERENCES dbo.ModelosScoring (NumeroVersion),
    CONSTRAINT FK_EvaluacionesCapacidadPago_BandasRiesgo FOREIGN KEY (BandaId)
        REFERENCES dbo.BandasRiesgo (Id),
    CONSTRAINT UQ_EvaluacionesCapacidadPago_NumeroEvaluacion UNIQUE (NumeroEvaluacion)
);
GO

/* ============================================================================
   16. DETALLES EVALUACION  (desglose por variable de una evaluación)
   ============================================================================ */
CREATE TABLE dbo.DetallesEvaluacion (
    Id                UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_DetallesEvaluacion PRIMARY KEY DEFAULT NEWID(),
    EvaluacionId       UNIQUEIDENTIFIER  NOT NULL,
    VariableId          UNIQUEIDENTIFIER  NOT NULL,

    CriterioAplicado      VARCHAR(200)      NULL,
    PuntajeObtenido          INT               NOT NULL,
    PuntajeMaximo              INT               NOT NULL,
    ValorEvaluado                 VARCHAR(300)      NOT NULL,
    EsManual                        BIT               NOT NULL DEFAULT 0,

    CONSTRAINT FK_DetallesEvaluacion_Evaluaciones FOREIGN KEY (EvaluacionId)
        REFERENCES dbo.EvaluacionesCapacidadPago (Id) ON DELETE CASCADE,
    CONSTRAINT FK_DetallesEvaluacion_VariablesScoring FOREIGN KEY (VariableId)
        REFERENCES dbo.VariablesScoring (Id)
);
GO

/* ============================================================================
   17. DOCUMENTOS  (checklist de documentos requeridos/adjuntados)
   ============================================================================ */
CREATE TABLE dbo.Documentos (
    Id              UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Documentos PRIMARY KEY DEFAULT NEWID(),
    ClienteId        UNIQUEIDENTIFIER  NULL,
    SolicitudId       UNIQUEIDENTIFIER  NULL,

    TipoDocumento       VARCHAR(100)      NOT NULL,
    NombreArchivo         VARCHAR(200)      NULL,
    Requerido               BIT               NOT NULL DEFAULT 1,
    Adjuntado                 BIT               NOT NULL DEFAULT 0,
    FechaAdjunto                DATETIME2         NULL,

    CONSTRAINT FK_Documentos_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id),
    CONSTRAINT FK_Documentos_Solicitudes FOREIGN KEY (SolicitudId)
        REFERENCES dbo.Solicitudes (Id),
    CONSTRAINT CK_Documentos_AlMenosUnaReferencia
        CHECK (ClienteId IS NOT NULL OR SolicitudId IS NOT NULL)
);
GO

/* ============================================================================
   FIN DEL SCRIPT — 18 tablas creadas (17 del modelo de negocio + PagosCuotas
   como tabla puente N:N). Para el diagrama:
   SSMS → base de datos → Database Diagrams → New Database Diagram →
   Add All → organizar y exportar como imagen/PDF para el documento.
   ============================================================================ */
