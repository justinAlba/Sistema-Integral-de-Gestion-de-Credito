/* ============================================================================
   SIGEC — Proceso estratégico: EVALUACIÓN DE CAPACIDAD DE PAGO (motor de scoring)
   Subconjunto del modelo de datos completo (ver SIGEC_ModeloDatos.sql), con
   solo las tablas que participan directamente en este proceso — pensado
   para generar UN diagrama aparte, enfocado, para el punto 4/6 de la Tarea 4.
   ============================================================================
   Tablas incluidas y su rol en el proceso:
     - Clientes / ActividadesEconomicas  → fuente de datos real que el motor lee
                                            (campoFuente) para evaluar variables.
     - Solicitudes                       → la solicitud concreta que se evalúa.
     - ModelosScoring                    → versión congelada y vigente del modelo
                                            (variables + bandas) usada al evaluar.
     - VariablesScoring / TramosScoring  → catálogo configurable: qué se mide y
                                            cuántos puntos vale cada tramo.
     - BandasRiesgo                      → a qué decisión corresponde el puntaje
                                            total obtenido.
     - EvaluacionesCapacidadPago         → el resultado de evaluar una solicitud.
     - DetallesEvaluacion                → desglose por variable de ese resultado.

   Uso: ejecutar en una base nueva/dedicada (ver línea CREATE DATABASE abajo) y
   generar el diagrama en SSMS → Database Diagrams → New Database Diagram →
   Add All.
   ============================================================================ */

-- Descomentar si se quiere una base dedicada solo a este diagrama:
-- CREATE DATABASE SIGEC_DIAGRAMA_EVALUACIONES;
-- GO
-- USE SIGEC_DIAGRAMA_EVALUACIONES;
-- GO

/* Limpieza (permite re-ejecutar sin errores) — orden inverso a las FK */
IF OBJECT_ID('dbo.DetallesEvaluacion', 'U') IS NOT NULL DROP TABLE dbo.DetallesEvaluacion;
IF OBJECT_ID('dbo.EvaluacionesCapacidadPago', 'U') IS NOT NULL DROP TABLE dbo.EvaluacionesCapacidadPago;
IF OBJECT_ID('dbo.Solicitudes', 'U') IS NOT NULL DROP TABLE dbo.Solicitudes;
IF OBJECT_ID('dbo.TramosScoring', 'U') IS NOT NULL DROP TABLE dbo.TramosScoring;
IF OBJECT_ID('dbo.BandasRiesgo', 'U') IS NOT NULL DROP TABLE dbo.BandasRiesgo;
IF OBJECT_ID('dbo.VariablesScoring', 'U') IS NOT NULL DROP TABLE dbo.VariablesScoring;
IF OBJECT_ID('dbo.ModelosScoring', 'U') IS NOT NULL DROP TABLE dbo.ModelosScoring;
IF OBJECT_ID('dbo.ActividadesEconomicas', 'U') IS NOT NULL DROP TABLE dbo.ActividadesEconomicas;
IF OBJECT_ID('dbo.Clientes', 'U') IS NOT NULL DROP TABLE dbo.Clientes;
GO

/* ============================================================================
   1. CLIENTES  (fuente real de datos que el motor de scoring lee)
   ============================================================================ */
CREATE TABLE dbo.Clientes (
    Id                  UNIQUEIDENTIFIER   NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY DEFAULT NEWID(),

    TipoDocumento       INT                NOT NULL, -- enum: 1=Cedula, 2=Pasaporte
    NumeroDocumento     VARCHAR(20)        NOT NULL,
    Nombres             VARCHAR(150)       NOT NULL,
    Apellidos           VARCHAR(150)       NOT NULL,
    FechaNacimiento     DATE               NOT NULL,
    Sexo                INT                NOT NULL, -- enum: 1=Masculino, 2=Femenino
    Nacionalidad        VARCHAR(80)        NOT NULL DEFAULT 'Dominicana',
    EstadoCivil         INT                NOT NULL, -- enum: 1=Soltero,2=Casado,3=UnionLibre,4=Divorciado,5=Viudo

    Telefono            VARCHAR(20)        NOT NULL,
    TelefonoAlterno     VARCHAR(20)        NULL,
    Email               VARCHAR(150)       NULL,

    Provincia           VARCHAR(80)        NOT NULL,
    Municipio           VARCHAR(80)        NOT NULL,
    Sector              VARCHAR(80)        NULL,
    Direccion           VARCHAR(250)       NOT NULL,

    ConyugeNombres      VARCHAR(150)       NULL,
    ConyugeApellidos    VARCHAR(150)       NULL,
    ConyugeDocumento    VARCHAR(20)        NULL,
    ConyugeTelefono     VARCHAR(20)        NULL,
    ConyugeOcupacion    VARCHAR(150)       NULL,

    Estado              INT                NOT NULL DEFAULT 1, -- enum: 1=Activo,2=Inactivo,3=Vetado
    FechaRegistro       DATETIME2          NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT UQ_Clientes_NumeroDocumento UNIQUE (NumeroDocumento)
);
GO

/* ============================================================================
   2. ACTIVIDADES ECONOMICAS  (snapshot socioeconómico 1:1 — alimenta el scoring)
   ============================================================================ */
CREATE TABLE dbo.ActividadesEconomicas (
    Id                          UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_ActividadesEconomicas PRIMARY KEY DEFAULT NEWID(),
    ClienteId                   UNIQUEIDENTIFIER  NOT NULL,

    SituacionLaboral            INT               NOT NULL, -- enum: 1=Empleado,2=Independiente,3=Desempleado,4=Jubilado,5=Estudiante

    NombreEmpresaEmpleador      VARCHAR(150)      NULL,
    CargoOcupacion              VARCHAR(100)      NULL,
    TiempoLaborandoMeses        INT               NULL,
    TelefonoEmpleador           VARCHAR(20)       NULL,

    NombreNegocioPropio         VARCHAR(150)      NULL,
    TipoNegocio                 VARCHAR(100)      NULL,
    TiempoNegocioMeses          INT               NULL,

    IngresoMensual               DECIMAL(14,2)     NOT NULL,
    OtrosIngresosMensuales       DECIMAL(14,2)     NOT NULL DEFAULT 0,
    GastosMensualesEstimados     DECIMAL(14,2)     NOT NULL DEFAULT 0,
    TieneAhorros                 BIT               NOT NULL DEFAULT 0,
    MontoAhorros                 DECIMAL(14,2)     NULL,
    RecibeRemesas                BIT               NOT NULL DEFAULT 0,
    MontoRemesasMensual          DECIMAL(14,2)     NULL,
    CantidadDependientes         INT               NOT NULL DEFAULT 0,

    CONSTRAINT FK_ActividadesEconomicas_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id) ON DELETE CASCADE,
    CONSTRAINT UQ_ActividadesEconomicas_ClienteId UNIQUE (ClienteId)
);
GO

/* ============================================================================
   3. MODELOS SCORING  (versión congelada y auditable del motor de scoring)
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
   4. VARIABLES SCORING  (variable evaluable del modelo — peso, grupo, campo fuente)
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
    CampoFuente      VARCHAR(50)       NULL, -- catálogo cerrado (CAMPOS_FUENTE); NULL = variable manual

    CONSTRAINT FK_VariablesScoring_ModelosScoring FOREIGN KEY (NumeroVersion)
        REFERENCES dbo.ModelosScoring (NumeroVersion) ON DELETE CASCADE
);
GO

/* ============================================================================
   5. TRAMOS SCORING  (rango numérico o valor categórico + puntaje, por variable)
   ============================================================================ */
CREATE TABLE dbo.TramosScoring (
    Id            UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_TramosScoring PRIMARY KEY DEFAULT NEWID(),
    VariableId    UNIQUEIDENTIFIER  NOT NULL,

    Tipo          INT               NOT NULL, -- enum: 1=Rango, 2=Categorico
    Desde         DECIMAL(14,2)     NULL,      -- aplica si Tipo = Rango
    Hasta         DECIMAL(14,2)     NULL,      -- aplica si Tipo = Rango
    Valor         VARCHAR(100)      NULL,      -- aplica si Tipo = Categorico
    Puntaje       INT               NOT NULL,

    CONSTRAINT FK_TramosScoring_VariablesScoring FOREIGN KEY (VariableId)
        REFERENCES dbo.VariablesScoring (Id) ON DELETE CASCADE
);
GO

/* ============================================================================
   6. BANDAS RIESGO  (rango de puntaje total → decisión)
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
   7. SOLICITUDES  (la solicitud concreta que se evalúa — versión reducida:
      solo columnas relevantes para este proceso, el modelo completo de
      Solicitudes está en SIGEC_ModeloDatos.sql)
   ============================================================================ */
CREATE TABLE dbo.Solicitudes (
    Id                     UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_Solicitudes PRIMARY KEY DEFAULT NEWID(),
    ClienteId               UNIQUEIDENTIFIER  NOT NULL,

    NumeroSolicitud          VARCHAR(20)       NOT NULL,
    FechaSolicitud             DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    Estado                       INT               NOT NULL, -- enum EstadoSolicitud
    MontoSolicitado                DECIMAL(14,2)     NOT NULL,
    PlazoSolicitadoMeses              INT               NOT NULL,

    CONSTRAINT FK_Solicitudes_Clientes FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes (Id),
    CONSTRAINT UQ_Solicitudes_NumeroSolicitud UNIQUE (NumeroSolicitud)
);
GO

/* ============================================================================
   8. EVALUACIONES CAPACIDAD PAGO  (resultado del motor de scoring por solicitud)
   ============================================================================ */
CREATE TABLE dbo.EvaluacionesCapacidadPago (
    Id                    UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_EvaluacionesCapacidadPago PRIMARY KEY DEFAULT NEWID(),
    SolicitudId            UNIQUEIDENTIFIER  NOT NULL,
    NumeroVersion            INT               NOT NULL,
    BandaId                    UNIQUEIDENTIFIER  NOT NULL,

    NumeroEvaluacion              VARCHAR(20)       NOT NULL,
    AnalistaCodigo                  VARCHAR(30)       NOT NULL,
    Fecha                             DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    PuntajeTotal                        INT               NOT NULL,
    DecisionPreliminar                    INT               NOT NULL, -- enum DecisionBanda
    DecisionFinal                           INT               NOT NULL DEFAULT 1, -- enum: 1=Pendiente,2=Aprobada,3=Rechazada
    Observaciones                             VARCHAR(500)      NULL,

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
   9. DETALLES EVALUACION  (desglose por variable de una evaluación)
   ============================================================================ */
CREATE TABLE dbo.DetallesEvaluacion (
    Id                UNIQUEIDENTIFIER  NOT NULL CONSTRAINT PK_DetallesEvaluacion PRIMARY KEY DEFAULT NEWID(),
    EvaluacionId       UNIQUEIDENTIFIER  NOT NULL,
    VariableId          UNIQUEIDENTIFIER  NOT NULL,

    CriterioAplicado      VARCHAR(200)      NULL,
    PuntajeObtenido          INT               NOT NULL,
    PuntajeMaximo               INT               NOT NULL,
    ValorEvaluado                  VARCHAR(300)      NOT NULL,
    EsManual                          BIT               NOT NULL DEFAULT 0,

    CONSTRAINT FK_DetallesEvaluacion_Evaluaciones FOREIGN KEY (EvaluacionId)
        REFERENCES dbo.EvaluacionesCapacidadPago (Id) ON DELETE CASCADE,
    CONSTRAINT FK_DetallesEvaluacion_VariablesScoring FOREIGN KEY (VariableId)
        REFERENCES dbo.VariablesScoring (Id)
);
GO

/* ============================================================================
   FIN — 9 tablas del proceso estratégico "Evaluación de capacidad de pago".
   Diagrama: SSMS → base de datos → Database Diagrams → New Database Diagram
   → Add All → organizar y exportar como imagen/PDF.
   ============================================================================ */
