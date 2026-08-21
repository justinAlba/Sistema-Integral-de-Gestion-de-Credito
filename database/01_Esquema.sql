IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260805185620_InitialClientes'
)
BEGIN
    CREATE TABLE [Clientes] (
        [Id] uniqueidentifier NOT NULL,
        [TipoDocumento] int NOT NULL,
        [NumeroDocumento] nvarchar(20) NOT NULL,
        [Nombres] nvarchar(150) NOT NULL,
        [Apellidos] nvarchar(150) NOT NULL,
        [FechaNacimiento] date NOT NULL,
        [Sexo] int NOT NULL,
        [Nacionalidad] nvarchar(80) NOT NULL,
        [EstadoCivil] int NOT NULL,
        [Telefono] nvarchar(20) NOT NULL,
        [TelefonoAlterno] nvarchar(20) NULL,
        [Email] nvarchar(150) NULL,
        [Provincia] nvarchar(80) NOT NULL,
        [Municipio] nvarchar(80) NOT NULL,
        [Sector] nvarchar(80) NULL,
        [Direccion] nvarchar(250) NOT NULL,
        [ConyugeNombres] nvarchar(150) NULL,
        [ConyugeApellidos] nvarchar(150) NULL,
        [ConyugeDocumento] nvarchar(20) NULL,
        [ConyugeTelefono] nvarchar(20) NULL,
        [ConyugeOcupacion] nvarchar(150) NULL,
        [Estado] int NOT NULL,
        [FechaRegistro] datetime2 NOT NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260805185620_InitialClientes'
)
BEGIN
    CREATE TABLE [ActividadesEconomicas] (
        [Id] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [SituacionLaboral] int NOT NULL,
        [NombreEmpresaEmpleador] nvarchar(150) NULL,
        [CargoOcupacion] nvarchar(100) NULL,
        [TiempoLaborandoMeses] int NULL,
        [TelefonoEmpleador] nvarchar(20) NULL,
        [NombreNegocioPropio] nvarchar(150) NULL,
        [TipoNegocio] nvarchar(100) NULL,
        [TiempoNegocioMeses] int NULL,
        [IngresoMensual] decimal(14,2) NOT NULL,
        [OtrosIngresosMensuales] decimal(14,2) NOT NULL,
        [TieneAhorros] bit NOT NULL,
        [MontoAhorros] decimal(14,2) NULL,
        [RecibeRemesas] bit NOT NULL,
        [MontoRemesasMensual] decimal(14,2) NULL,
        [CantidadDependientes] int NOT NULL,
        CONSTRAINT [PK_ActividadesEconomicas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ActividadesEconomicas_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260805185620_InitialClientes'
)
BEGIN
    CREATE TABLE [EmpresasParticipacion] (
        [Id] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [NombreEmpresa] nvarchar(150) NOT NULL,
        [Rnc] nvarchar(20) NULL,
        [TipoRelacion] int NOT NULL,
        [PorcentajeParticipacion] decimal(5,2) NULL,
        [ActividadEmpresa] nvarchar(150) NULL,
        CONSTRAINT [PK_EmpresasParticipacion] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmpresasParticipacion_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260805185620_InitialClientes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ActividadesEconomicas_ClienteId] ON [ActividadesEconomicas] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260805185620_InitialClientes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_NumeroDocumento] ON [Clientes] ([NumeroDocumento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260805185620_InitialClientes'
)
BEGIN
    CREATE INDEX [IX_EmpresasParticipacion_ClienteId] ON [EmpresasParticipacion] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260805185620_InitialClientes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260805185620_InitialClientes', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260806161325_AgregarGastosMensualesEstimados'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [GastosMensualesEstimados] decimal(14,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260806161325_AgregarGastosMensualesEstimados'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260806161325_AgregarGastosMensualesEstimados', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Acreedores] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [TipoInstitucion] nvarchar(40) NOT NULL,
        [EsInterno] bit NOT NULL DEFAULT CAST(0 AS bit),
        CONSTRAINT [PK_Acreedores] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [ClasificacionesPrestamo] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [DiasMoraDesde] int NOT NULL,
        [DiasMoraHasta] int NULL,
        [PorcentajeProvision] decimal(9,4) NOT NULL DEFAULT 0.0,
        CONSTRAINT [PK_ClasificacionesPrestamo] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [DestinosCredito] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [BienSeAprecia] bit NOT NULL DEFAULT CAST(0 AS bit),
        [BienSeConsume] bit NOT NULL DEFAULT CAST(0 AS bit),
        [SirveComoGarantia] bit NOT NULL DEFAULT CAST(0 AS bit),
        [GeneraGastosRecurrentes] bit NOT NULL DEFAULT CAST(0 AS bit),
        [EsProductivo] bit NOT NULL DEFAULT CAST(0 AS bit),
        [EsDiscrecional] bit NOT NULL DEFAULT CAST(0 AS bit),
        [RiesgoDeterioro] bit NOT NULL DEFAULT CAST(0 AS bit),
        [PermiteReintegro] bit NOT NULL DEFAULT CAST(0 AS bit),
        [FactorCapacidad] decimal(9,4) NOT NULL DEFAULT 1.0,
        [RequiereGarantia] bit NOT NULL DEFAULT CAST(0 AS bit),
        [RequiereSeguro] bit NOT NULL DEFAULT CAST(0 AS bit),
        [RequiereEvidenciaUso] bit NOT NULL DEFAULT CAST(0 AS bit),
        [PuntajeScoring] decimal(9,2) NOT NULL DEFAULT 0.0,
        CONSTRAINT [PK_DestinosCredito] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DestinosCredito_Factor] CHECK ([FactorCapacidad] BETWEEN 0.90 AND 1.05)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [GruposGarantia] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [PuntajeScoring] decimal(9,2) NOT NULL DEFAULT 0.0,
        [CoberturaMinima] decimal(9,4) NOT NULL DEFAULT 1.0,
        CONSTRAINT [PK_GruposGarantia] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Monedas] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Simbolo] nvarchar(5) NOT NULL,
        [EsLocal] bit NOT NULL DEFAULT CAST(0 AS bit),
        CONSTRAINT [PK_Monedas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [OrigenesDato] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [BloqueaEvaluacion] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Descripcion] nvarchar(300) NULL,
        CONSTRAINT [PK_OrigenesDato] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Permisos] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Modulo] nvarchar(40) NOT NULL,
        [Descripcion] nvarchar(250) NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Permisos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Provincias] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Provincias] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Descripcion] nvarchar(250) NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [SituacionesLaborales] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [PuntajeScoring] decimal(9,2) NOT NULL DEFAULT 0.0,
        [AniosMinimos] decimal(9,2) NULL,
        CONSTRAINT [PK_SituacionesLaborales] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [TiposDocumento] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [AplicaACliente] bit NOT NULL DEFAULT CAST(0 AS bit),
        [AplicaASolicitud] bit NOT NULL DEFAULT CAST(0 AS bit),
        [ObligatorioPorDefecto] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_TiposDocumento] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [TiposGarantia] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [RequiereTasacion] bit NOT NULL DEFAULT CAST(1 AS bit),
        [VigenciaTasacionMeses] int NULL,
        CONSTRAINT [PK_TiposGarantia] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [TiposProducto] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [MontoMinimo] decimal(18,2) NOT NULL,
        [MontoMaximo] decimal(18,2) NOT NULL,
        [PlazoMinimoMeses] int NOT NULL,
        [PlazoMaximoMeses] int NOT NULL,
        [TasaAnualDefecto] decimal(9,4) NOT NULL,
        [ExigeGarantia] bit NOT NULL DEFAULT CAST(0 AS bit),
        [AdmiteInicial] bit NOT NULL DEFAULT CAST(0 AS bit),
        [PuntajeScoring] decimal(9,2) NOT NULL DEFAULT 0.0,
        CONSTRAINT [PK_TiposProducto] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_TiposProducto_Montos] CHECK ([MontoMinimo] > 0 AND [MontoMaximo] >= [MontoMinimo]),
        CONSTRAINT [CK_TiposProducto_Plazos] CHECK ([PlazoMinimoMeses] > 0 AND [PlazoMaximoMeses] >= [PlazoMinimoMeses])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [TiposRelacionado] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [ComputaIngresoPorDefecto] bit NOT NULL DEFAULT CAST(1 AS bit),
        [EsUnicoPorSolicitud] bit NOT NULL DEFAULT CAST(0 AS bit),
        CONSTRAINT [PK_TiposRelacionado] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] uniqueidentifier NOT NULL,
        [NombreUsuario] nvarchar(50) NOT NULL,
        [HashContrasena] nvarchar(200) NOT NULL,
        [Nombres] nvarchar(100) NOT NULL,
        [Apellidos] nvarchar(100) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [CodigoEmpleado] nvarchar(20) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [FechaUltimoAcceso] datetime2 NULL,
        [IntentosFallidos] int NOT NULL DEFAULT 0,
        [FechaBloqueo] datetime2 NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Usuarios_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]),
        CONSTRAINT [FK_Usuarios_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Municipios] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [ProvinciaId] int NOT NULL,
        CONSTRAINT [PK_Municipios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Municipios_Provincias_ProvinciaId] FOREIGN KEY ([ProvinciaId]) REFERENCES [Provincias] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [RolesPermisos] (
        [RolId] int NOT NULL,
        [PermisoId] int NOT NULL,
        [FechaAsignacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_RolesPermisos] PRIMARY KEY ([RolId], [PermisoId]),
        CONSTRAINT [FK_RolesPermisos_Permisos_PermisoId] FOREIGN KEY ([PermisoId]) REFERENCES [Permisos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RolesPermisos_Roles_RolId] FOREIGN KEY ([RolId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [RequisitosDestino] (
        [DestinoCreditoId] int NOT NULL,
        [TipoDocumentoId] int NOT NULL,
        [Obligatorio] bit NOT NULL DEFAULT CAST(1 AS bit),
        [MontoDesde] decimal(18,2) NULL,
        CONSTRAINT [PK_RequisitosDestino] PRIMARY KEY ([DestinoCreditoId], [TipoDocumentoId]),
        CONSTRAINT [FK_RequisitosDestino_DestinosCredito_DestinoCreditoId] FOREIGN KEY ([DestinoCreditoId]) REFERENCES [DestinosCredito] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RequisitosDestino_TiposDocumento_TipoDocumentoId] FOREIGN KEY ([TipoDocumentoId]) REFERENCES [TiposDocumento] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [UsuariosRoles] (
        [UsuarioId] uniqueidentifier NOT NULL,
        [RolId] int NOT NULL,
        [FechaAsignacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_UsuariosRoles] PRIMARY KEY ([UsuarioId], [RolId]),
        CONSTRAINT [FK_UsuariosRoles_Roles_RolId] FOREIGN KEY ([RolId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UsuariosRoles_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE TABLE [Sectores] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [MunicipioId] int NOT NULL,
        CONSTRAINT [PK_Sectores] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Sectores_Municipios_MunicipioId] FOREIGN KEY ([MunicipioId]) REFERENCES [Municipios] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Acreedores_Codigo] ON [Acreedores] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_Acreedores_TipoInstitucion] ON [Acreedores] ([TipoInstitucion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ClasificacionesPrestamo_Codigo] ON [ClasificacionesPrestamo] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DestinosCredito_Codigo] ON [DestinosCredito] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_GruposGarantia_Codigo] ON [GruposGarantia] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Monedas_Codigo] ON [Monedas] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Monedas_EsLocal] ON [Monedas] ([EsLocal]) WHERE [EsLocal] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Municipios_Codigo] ON [Municipios] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_Municipios_ProvinciaId] ON [Municipios] ([ProvinciaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OrigenesDato_Codigo] ON [OrigenesDato] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Permisos_Codigo] ON [Permisos] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_Permisos_Modulo] ON [Permisos] ([Modulo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Provincias_Codigo] ON [Provincias] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_RequisitosDestino_TipoDocumentoId] ON [RequisitosDestino] ([TipoDocumentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Codigo] ON [Roles] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_RolesPermisos_PermisoId] ON [RolesPermisos] ([PermisoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Sectores_Codigo] ON [Sectores] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_Sectores_MunicipioId] ON [Sectores] ([MunicipioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SituacionesLaborales_Codigo] ON [SituacionesLaborales] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TiposDocumento_Codigo] ON [TiposDocumento] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TiposGarantia_Codigo] ON [TiposGarantia] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TiposProducto_Codigo] ON [TiposProducto] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TiposRelacionado_Codigo] ON [TiposRelacionado] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_Usuarios_Activo] ON [Usuarios] ([Activo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_CodigoEmpleado] ON [Usuarios] ([CodigoEmpleado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Email] ON [Usuarios] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_NombreUsuario] ON [Usuarios] ([NombreUsuario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_Usuarios_UsuarioCreacionId] ON [Usuarios] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_Usuarios_UsuarioModificacionId] ON [Usuarios] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    CREATE INDEX [IX_UsuariosRoles_RolId] ON [UsuariosRoles] ([RolId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810032646_Fase1_ModulosABC'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260810032646_Fase1_ModulosABC', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT [PK_ActividadesEconomicas];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DROP INDEX [IX_ActividadesEconomicas_ClienteId] ON [ActividadesEconomicas];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmpresasParticipacion]') AND [c].[name] = N'ActividadEmpresa');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [EmpresasParticipacion] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [EmpresasParticipacion] DROP COLUMN [ActividadEmpresa];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'ConyugeApellidos');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [ConyugeApellidos];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'ConyugeDocumento');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [ConyugeDocumento];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'ConyugeNombres');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [ConyugeNombres];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'ConyugeOcupacion');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [ConyugeOcupacion];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'ConyugeTelefono');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [ConyugeTelefono];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'Municipio');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [Municipio];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'Provincia');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [Provincia];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'Sector');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [Clientes] DROP COLUMN [Sector];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var9 nvarchar(max);
    SELECT @var9 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'Id');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var9 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [Id];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var10 nvarchar(max);
    SELECT @var10 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'CargoOcupacion');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var10 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [CargoOcupacion];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var11 nvarchar(max);
    SELECT @var11 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'GastosMensualesEstimados');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var11 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [GastosMensualesEstimados];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var12 nvarchar(max);
    SELECT @var12 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'MontoAhorros');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var12 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [MontoAhorros];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var13 nvarchar(max);
    SELECT @var13 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'MontoRemesasMensual');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var13 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [MontoRemesasMensual];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var14 nvarchar(max);
    SELECT @var14 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'NombreEmpresaEmpleador');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var14 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [NombreEmpresaEmpleador];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var15 nvarchar(max);
    SELECT @var15 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'OtrosIngresosMensuales');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var15 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [OtrosIngresosMensuales];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var16 nvarchar(max);
    SELECT @var16 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'RecibeRemesas');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var16 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [RecibeRemesas];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var17 nvarchar(max);
    SELECT @var17 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'TelefonoEmpleador');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var17 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [TelefonoEmpleador];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var18 nvarchar(max);
    SELECT @var18 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'TiempoLaborandoMeses');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var18 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [TiempoLaborandoMeses];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var19 nvarchar(max);
    SELECT @var19 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'TiempoNegocioMeses');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var19 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [TiempoNegocioMeses];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var20 nvarchar(max);
    SELECT @var20 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'TieneAhorros');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var20 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [TieneAhorros];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var21 nvarchar(max);
    SELECT @var21 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'TipoNegocio');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var21 + ';');
    ALTER TABLE [ActividadesEconomicas] DROP COLUMN [TipoNegocio];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    EXEC sp_rename N'[ActividadesEconomicas].[SituacionLaboral]', N'SituacionLaboralId', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    EXEC sp_rename N'[ActividadesEconomicas].[NombreNegocioPropio]', N'Ocupacion', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var22 nvarchar(max);
    SELECT @var22 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmpresasParticipacion]') AND [c].[name] = N'PorcentajeParticipacion');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [EmpresasParticipacion] DROP CONSTRAINT ' + @var22 + ';');
    ALTER TABLE [EmpresasParticipacion] ALTER COLUMN [PorcentajeParticipacion] decimal(9,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var23 nvarchar(max);
    SELECT @var23 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmpresasParticipacion]') AND [c].[name] = N'NombreEmpresa');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [EmpresasParticipacion] DROP CONSTRAINT ' + @var23 + ';');
    ALTER TABLE [EmpresasParticipacion] ALTER COLUMN [NombreEmpresa] nvarchar(200) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [EmpresasParticipacion] ADD [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME());
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [EmpresasParticipacion] ADD [FechaModificacion] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [EmpresasParticipacion] ADD [UsuarioCreacionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [EmpresasParticipacion] ADD [UsuarioModificacionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var24 nvarchar(max);
    SELECT @var24 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'FechaRegistro');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var24 + ';');
    ALTER TABLE [Clientes] ADD DEFAULT (SYSUTCDATETIME()) FOR [FechaRegistro];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME());
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD [FechaModificacion] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD [SectorId] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD [UsuarioCreacionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD [UsuarioModificacionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var25 nvarchar(max);
    SELECT @var25 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'IngresoMensual');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var25 + ';');
    ALTER TABLE [ActividadesEconomicas] ALTER COLUMN [IngresoMensual] decimal(18,2) NOT NULL;
    ALTER TABLE [ActividadesEconomicas] ADD DEFAULT 0.0 FOR [IngresoMensual];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    DECLARE @var26 nvarchar(max);
    SELECT @var26 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActividadesEconomicas]') AND [c].[name] = N'CantidadDependientes');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [ActividadesEconomicas] DROP CONSTRAINT ' + @var26 + ';');
    ALTER TABLE [ActividadesEconomicas] ADD DEFAULT 0 FOR [CantidadDependientes];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [Ahorros] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME());
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [FechaIngresoEmpleo] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [FechaModificacion] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [GastosMensuales] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [NombreEmpleador] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [OtrosIngresos] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [Remesas] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [UsuarioCreacionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [UsuarioModificacionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [PK_ActividadesEconomicas] PRIMARY KEY ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [Conyuges] (
        [ClienteId] uniqueidentifier NOT NULL,
        [ConyugeClienteId] uniqueidentifier NULL,
        [Nombres] nvarchar(150) NOT NULL,
        [Apellidos] nvarchar(150) NOT NULL,
        [NumeroDocumento] nvarchar(20) NULL,
        [Telefono] nvarchar(20) NULL,
        [Ocupacion] nvarchar(150) NULL,
        [IngresoMensual] decimal(18,2) NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Conyuges] PRIMARY KEY ([ClienteId]),
        CONSTRAINT [FK_Conyuges_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Conyuges_Clientes_ConyugeClienteId] FOREIGN KEY ([ConyugeClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Conyuges_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Conyuges_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [Solicitudes] (
        [Id] uniqueidentifier NOT NULL,
        [NumeroSolicitud] nvarchar(20) NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [TipoProductoId] int NOT NULL,
        [DestinoCreditoId] int NOT NULL,
        [ClasificacionPrestamoId] int NULL,
        [Estado] int NOT NULL DEFAULT 1,
        [FechaSolicitud] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [AnalistaAsignadoId] uniqueidentifier NULL,
        [NotasAdicionales] nvarchar(500) NULL,
        [MotivoRechazo] nvarchar(500) NULL,
        [FechaDecision] datetime2 NULL,
        [UsuarioDecisionId] uniqueidentifier NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Solicitudes] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Solicitudes_Estado] CHECK ([Estado] BETWEEN 1 AND 7),
        CONSTRAINT [CK_Solicitudes_MotivoRechazo] CHECK ([Estado] <> 6 OR [MotivoRechazo] IS NOT NULL),
        CONSTRAINT [FK_Solicitudes_ClasificacionesPrestamo_ClasificacionPrestamoId] FOREIGN KEY ([ClasificacionPrestamoId]) REFERENCES [ClasificacionesPrestamo] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Solicitudes_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Solicitudes_DestinosCredito_DestinoCreditoId] FOREIGN KEY ([DestinoCreditoId]) REFERENCES [DestinosCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Solicitudes_TiposProducto_TipoProductoId] FOREIGN KEY ([TipoProductoId]) REFERENCES [TiposProducto] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Solicitudes_Usuarios_AnalistaAsignadoId] FOREIGN KEY ([AnalistaAsignadoId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Solicitudes_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Solicitudes_Usuarios_UsuarioDecisionId] FOREIGN KEY ([UsuarioDecisionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Solicitudes_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [ValidacionesCedula] (
        [Id] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NULL,
        [NumeroCedula] nvarchar(20) NOT NULL,
        [DigitoVerificadorValido] bit NOT NULL,
        [ConsultaJceRealizada] bit NOT NULL DEFAULT CAST(0 AS bit),
        [VigenteEnJce] bit NULL,
        [RespuestaCruda] nvarchar(max) NULL,
        [Proveedor] nvarchar(20) NOT NULL,
        [FechaConsulta] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_ValidacionesCedula] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ValidacionesCedula_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ValidacionesCedula_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ValidacionesCedula_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [CondicionesCredito] (
        [Id] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [Tipo] int NOT NULL,
        [Monto] decimal(18,2) NOT NULL,
        [PlazoMeses] int NOT NULL,
        [TasaAnual] decimal(9,4) NOT NULL,
        [TasaMoratoria] decimal(9,4) NOT NULL DEFAULT 0.0,
        [MetodoAmortizacion] int NOT NULL DEFAULT 1,
        [Periodicidad] int NOT NULL DEFAULT 3,
        [MontoInicial] decimal(18,2) NOT NULL DEFAULT 0.0,
        [IncluyeSeguro] bit NOT NULL DEFAULT CAST(0 AS bit),
        [ComisionPorcentaje] decimal(9,4) NOT NULL DEFAULT 0.0,
        [DiasGracia] int NOT NULL DEFAULT 0,
        [DiaPago] int NULL,
        [CuotaCalculada] decimal(18,2) NULL,
        [FechaInicioPrevista] date NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_CondicionesCredito] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CondicionesCredito_MetodoAmortizacion] CHECK ([MetodoAmortizacion] BETWEEN 1 AND 2),
        CONSTRAINT [CK_CondicionesCredito_Monto] CHECK ([Monto] > 0),
        CONSTRAINT [CK_CondicionesCredito_Periodicidad] CHECK ([Periodicidad] BETWEEN 1 AND 3),
        CONSTRAINT [CK_CondicionesCredito_Plazo] CHECK ([PlazoMeses] > 0),
        CONSTRAINT [CK_CondicionesCredito_Tasa] CHECK ([TasaAnual] BETWEEN 0 AND 100),
        CONSTRAINT [CK_CondicionesCredito_Tipo] CHECK ([Tipo] BETWEEN 1 AND 4),
        CONSTRAINT [FK_CondicionesCredito_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CondicionesCredito_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CondicionesCredito_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [Documentos] (
        [Id] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NULL,
        [SolicitudId] uniqueidentifier NULL,
        [TipoDocumentoId] int NOT NULL,
        [NombreArchivo] nvarchar(250) NULL,
        [RutaAlmacenamiento] nvarchar(500) NULL,
        [Requerido] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Adjuntado] bit NOT NULL DEFAULT CAST(0 AS bit),
        [FechaAdjunto] datetime2 NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Documentos] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Documentos_AlMenosUnaReferencia] CHECK ([ClienteId] IS NOT NULL OR [SolicitudId] IS NOT NULL),
        CONSTRAINT [FK_Documentos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documentos_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documentos_TiposDocumento_TipoDocumentoId] FOREIGN KEY ([TipoDocumentoId]) REFERENCES [TiposDocumento] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documentos_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documentos_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [Garantias] (
        [Id] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [PrestamoId] uniqueidentifier NULL,
        [TipoGarantiaId] int NOT NULL,
        [GrupoGarantiaId] int NOT NULL,
        [Descripcion] nvarchar(300) NOT NULL,
        [ValorTasado] decimal(18,2) NOT NULL,
        [FechaTasacion] date NULL,
        [FechaVencimientoTasacion] date NULL,
        [UbicacionOMatricula] nvarchar(150) NULL,
        [Estado] int NOT NULL DEFAULT 1,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Garantias] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Garantias_Estado] CHECK ([Estado] BETWEEN 1 AND 3),
        CONSTRAINT [CK_Garantias_ValorTasado] CHECK ([ValorTasado] > 0),
        CONSTRAINT [FK_Garantias_GruposGarantia_GrupoGarantiaId] FOREIGN KEY ([GrupoGarantiaId]) REFERENCES [GruposGarantia] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Garantias_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Garantias_TiposGarantia_TipoGarantiaId] FOREIGN KEY ([TipoGarantiaId]) REFERENCES [TiposGarantia] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Garantias_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Garantias_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [RelacionadosSolicitud] (
        [Id] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [TipoRelacionadoId] int NOT NULL,
        [EsTitular] bit NOT NULL DEFAULT CAST(0 AS bit),
        [ComputaIngreso] bit NOT NULL DEFAULT CAST(1 AS bit),
        [IngresoReconocido] decimal(18,2) NULL,
        [JustificacionIngreso] nvarchar(300) NULL,
        [Orden] int NOT NULL DEFAULT 0,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_RelacionadosSolicitud] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RelacionadosSolicitud_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RelacionadosSolicitud_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RelacionadosSolicitud_TiposRelacionado_TipoRelacionadoId] FOREIGN KEY ([TipoRelacionadoId]) REFERENCES [TiposRelacionado] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RelacionadosSolicitud_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RelacionadosSolicitud_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [Amortizaciones] (
        [CondicionCreditoId] uniqueidentifier NOT NULL,
        [Numero] int NOT NULL,
        [FechaVencimiento] date NOT NULL,
        [Capital] decimal(18,2) NOT NULL,
        [Interes] decimal(18,2) NOT NULL,
        [Seguro] decimal(18,2) NOT NULL DEFAULT 0.0,
        [CuotaTotal] decimal(18,2) NOT NULL,
        [SaldoPendiente] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Amortizaciones] PRIMARY KEY ([CondicionCreditoId], [Numero]),
        CONSTRAINT [FK_Amortizaciones_CondicionesCredito_CondicionCreditoId] FOREIGN KEY ([CondicionCreditoId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [Seguros] (
        [Id] uniqueidentifier NOT NULL,
        [CondicionCreditoId] uniqueidentifier NOT NULL,
        [TipoSeguro] int NOT NULL,
        [Aseguradora] nvarchar(150) NULL,
        [NumeroPoliza] nvarchar(50) NULL,
        [PrimaMensual] decimal(18,2) NOT NULL DEFAULT 0.0,
        [SumaAsegurada] decimal(18,2) NULL,
        [FechaVencimiento] date NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Seguros] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Seguros_TipoSeguro] CHECK ([TipoSeguro] BETWEEN 1 AND 3),
        CONSTRAINT [FK_Seguros_CondicionesCredito_CondicionCreditoId] FOREIGN KEY ([CondicionCreditoId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Seguros_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Seguros_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE TABLE [ConsentimientosBuro] (
        [Id] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [Medio] int NOT NULL,
        [Alcance] nvarchar(200) NULL,
        [FechaOtorgamiento] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [FechaVencimiento] date NULL,
        [DocumentoId] uniqueidentifier NULL,
        [Revocado] bit NOT NULL DEFAULT CAST(0 AS bit),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_ConsentimientosBuro] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ConsentimientosBuro_Medio] CHECK ([Medio] BETWEEN 1 AND 3),
        CONSTRAINT [FK_ConsentimientosBuro_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsentimientosBuro_Documentos_DocumentoId] FOREIGN KEY ([DocumentoId]) REFERENCES [Documentos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsentimientosBuro_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsentimientosBuro_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsentimientosBuro_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_EmpresasParticipacion_UsuarioCreacionId] ON [EmpresasParticipacion] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_EmpresasParticipacion_UsuarioModificacionId] ON [EmpresasParticipacion] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    EXEC(N'ALTER TABLE [EmpresasParticipacion] ADD CONSTRAINT [CK_EmpresasParticipacion_TipoRelacion] CHECK ([TipoRelacion] BETWEEN 1 AND 4)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Clientes_Apellidos] ON [Clientes] ([Apellidos]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Clientes_Estado] ON [Clientes] ([Estado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Clientes_FechaRegistro] ON [Clientes] ([FechaRegistro]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Clientes_Nombres] ON [Clientes] ([Nombres]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Clientes_SectorId] ON [Clientes] ([SectorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Clientes_UsuarioCreacionId] ON [Clientes] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Clientes_UsuarioModificacionId] ON [Clientes] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ActividadesEconomicas_SituacionLaboralId] ON [ActividadesEconomicas] ([SituacionLaboralId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ActividadesEconomicas_UsuarioCreacionId] ON [ActividadesEconomicas] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ActividadesEconomicas_UsuarioModificacionId] ON [ActividadesEconomicas] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    EXEC(N'ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [CK_ActividadesEconomicas_Montos] CHECK ([IngresoMensual] >= 0 AND [OtrosIngresos] >= 0 AND [Remesas] >= 0 AND [GastosMensuales] >= 0 AND [Ahorros] >= 0 AND [CantidadDependientes] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_CondicionesCredito_SolicitudId] ON [CondicionesCredito] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_CondicionesCredito_Tipo] ON [CondicionesCredito] ([Tipo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_CondicionesCredito_UsuarioCreacionId] ON [CondicionesCredito] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_CondicionesCredito_UsuarioModificacionId] ON [CondicionesCredito] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ConsentimientosBuro_ClienteId] ON [ConsentimientosBuro] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ConsentimientosBuro_DocumentoId] ON [ConsentimientosBuro] ([DocumentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ConsentimientosBuro_FechaOtorgamiento] ON [ConsentimientosBuro] ([FechaOtorgamiento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ConsentimientosBuro_FechaVencimiento] ON [ConsentimientosBuro] ([FechaVencimiento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ConsentimientosBuro_SolicitudId] ON [ConsentimientosBuro] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ConsentimientosBuro_UsuarioCreacionId] ON [ConsentimientosBuro] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ConsentimientosBuro_UsuarioModificacionId] ON [ConsentimientosBuro] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Conyuges_ConyugeClienteId] ON [Conyuges] ([ConyugeClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Conyuges_NumeroDocumento] ON [Conyuges] ([NumeroDocumento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Conyuges_UsuarioCreacionId] ON [Conyuges] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Conyuges_UsuarioModificacionId] ON [Conyuges] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Documentos_Adjuntado] ON [Documentos] ([Adjuntado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Documentos_ClienteId] ON [Documentos] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Documentos_SolicitudId] ON [Documentos] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Documentos_TipoDocumentoId] ON [Documentos] ([TipoDocumentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Documentos_UsuarioCreacionId] ON [Documentos] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Documentos_UsuarioModificacionId] ON [Documentos] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Garantias_Estado] ON [Garantias] ([Estado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Garantias_FechaVencimientoTasacion] ON [Garantias] ([FechaVencimientoTasacion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Garantias_GrupoGarantiaId] ON [Garantias] ([GrupoGarantiaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Garantias_SolicitudId] ON [Garantias] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Garantias_TipoGarantiaId] ON [Garantias] ([TipoGarantiaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Garantias_UsuarioCreacionId] ON [Garantias] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Garantias_UsuarioModificacionId] ON [Garantias] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_RelacionadosSolicitud_ClienteId] ON [RelacionadosSolicitud] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_RelacionadosSolicitud_ComputaIngreso] ON [RelacionadosSolicitud] ([ComputaIngreso]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_RelacionadosSolicitud_TipoRelacionadoId] ON [RelacionadosSolicitud] ([TipoRelacionadoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_RelacionadosSolicitud_UsuarioCreacionId] ON [RelacionadosSolicitud] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_RelacionadosSolicitud_UsuarioModificacionId] ON [RelacionadosSolicitud] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_RelacionadosSolicitud_Titular] ON [RelacionadosSolicitud] ([SolicitudId]) WHERE [EsTitular] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Seguros_CondicionCreditoId] ON [Seguros] ([CondicionCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Seguros_UsuarioCreacionId] ON [Seguros] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Seguros_UsuarioModificacionId] ON [Seguros] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_AnalistaAsignadoId] ON [Solicitudes] ([AnalistaAsignadoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_ClasificacionPrestamoId] ON [Solicitudes] ([ClasificacionPrestamoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_ClienteId] ON [Solicitudes] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_DestinoCreditoId] ON [Solicitudes] ([DestinoCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_Estado] ON [Solicitudes] ([Estado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_FechaSolicitud] ON [Solicitudes] ([FechaSolicitud]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Solicitudes_NumeroSolicitud] ON [Solicitudes] ([NumeroSolicitud]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_TipoProductoId] ON [Solicitudes] ([TipoProductoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_UsuarioCreacionId] ON [Solicitudes] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_UsuarioDecisionId] ON [Solicitudes] ([UsuarioDecisionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_UsuarioModificacionId] ON [Solicitudes] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ValidacionesCedula_ClienteId] ON [ValidacionesCedula] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ValidacionesCedula_FechaConsulta] ON [ValidacionesCedula] ([FechaConsulta]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ValidacionesCedula_NumeroCedula] ON [ValidacionesCedula] ([NumeroCedula]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ValidacionesCedula_UsuarioCreacionId] ON [ValidacionesCedula] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    CREATE INDEX [IX_ValidacionesCedula_UsuarioModificacionId] ON [ValidacionesCedula] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [FK_ActividadesEconomicas_SituacionesLaborales_SituacionLaboralId] FOREIGN KEY ([SituacionLaboralId]) REFERENCES [SituacionesLaborales] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [FK_ActividadesEconomicas_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [FK_ActividadesEconomicas_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD CONSTRAINT [FK_Clientes_Sectores_SectorId] FOREIGN KEY ([SectorId]) REFERENCES [Sectores] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD CONSTRAINT [FK_Clientes_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [Clientes] ADD CONSTRAINT [FK_Clientes_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [EmpresasParticipacion] ADD CONSTRAINT [FK_EmpresasParticipacion_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    ALTER TABLE [EmpresasParticipacion] ADD CONSTRAINT [FK_EmpresasParticipacion_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810034309_Fase1_ModulosDE'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260810034309_Fase1_ModulosDE', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [ConsultasBuro] (
        [Id] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [ConsentimientoId] uniqueidentifier NOT NULL,
        [Proveedor] nvarchar(30) NOT NULL,
        [Score] int NOT NULL,
        [FechaConsulta] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [MonedaLocalId] int NOT NULL,
        [TasaCambio] decimal(9,4) NOT NULL DEFAULT 1.0,
        [RespuestaCruda] nvarchar(max) NULL,
        [CantidadCuentas] int NOT NULL DEFAULT 0,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_ConsultasBuro] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ConsultasBuro_Score] CHECK ([Score] BETWEEN 150 AND 950),
        CONSTRAINT [FK_ConsultasBuro_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsultasBuro_ConsentimientosBuro_ConsentimientoId] FOREIGN KEY ([ConsentimientoId]) REFERENCES [ConsentimientosBuro] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsultasBuro_Monedas_MonedaLocalId] FOREIGN KEY ([MonedaLocalId]) REFERENCES [Monedas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsultasBuro_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsultasBuro_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsultasBuro_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [ModelosScoring] (
        [Id] uniqueidentifier NOT NULL,
        [NumeroVersion] int NOT NULL,
        [Nombre] nvarchar(150) NOT NULL,
        [Estado] int NOT NULL DEFAULT 1,
        [EsVigente] bit NOT NULL DEFAULT CAST(0 AS bit),
        [PuntajeMaximoTotal] decimal(9,2) NOT NULL DEFAULT 100.0,
        [FechaPublicacion] datetime2 NULL,
        [FechaArchivado] datetime2 NULL,
        [Notas] nvarchar(1000) NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_ModelosScoring] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ModelosScoring_Estado] CHECK ([Estado] BETWEEN 1 AND 3),
        CONSTRAINT [FK_ModelosScoring_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ModelosScoring_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [PoliticasCredito] (
        [Id] uniqueidentifier NOT NULL,
        [NumeroVersion] int NOT NULL,
        [EsVigente] bit NOT NULL DEFAULT CAST(0 AS bit),
        [UmbralAprobacion] decimal(9,4) NOT NULL,
        [MinimoBaseEvaluable] decimal(9,2) NOT NULL,
        [PorcentajeMaxEndeudamiento] decimal(9,4) NOT NULL,
        [PorcentajeMaxComprometible] decimal(9,4) NOT NULL,
        [FactorDestinoMaximo] decimal(9,4) NOT NULL DEFAULT 1.05,
        [VigenciaBuroDias] int NOT NULL DEFAULT 30,
        [MontoMaximoSinComite] decimal(18,2) NULL,
        [FechaVigenciaDesde] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [FechaVigenciaHasta] datetime2 NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_PoliticasCredito] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PoliticasCredito_MaxComprometible] CHECK ([PorcentajeMaxComprometible] BETWEEN 0 AND 100),
        CONSTRAINT [CK_PoliticasCredito_MaxEndeudamiento] CHECK ([PorcentajeMaxEndeudamiento] BETWEEN 0 AND 100),
        CONSTRAINT [CK_PoliticasCredito_Umbral] CHECK ([UmbralAprobacion] BETWEEN 0 AND 100),
        CONSTRAINT [FK_PoliticasCredito_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PoliticasCredito_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [CuentasBuro] (
        [Id] uniqueidentifier NOT NULL,
        [ConsultaBuroId] uniqueidentifier NOT NULL,
        [AcreedorId] int NOT NULL,
        [TipoProducto] int NOT NULL,
        [NumeroCuenta] nvarchar(50) NULL,
        [MonedaId] int NOT NULL,
        [LimiteCredito] decimal(18,2) NULL,
        [BalanceActual] decimal(18,2) NOT NULL DEFAULT 0.0,
        [BalanceEnMora] decimal(18,2) NOT NULL DEFAULT 0.0,
        [CuotaMinima] decimal(18,2) NOT NULL DEFAULT 0.0,
        [FechaApertura] date NULL,
        [FechaCierre] date NULL,
        [Estatus] int NOT NULL,
        [MontoMaximoAprobado] decimal(18,2) NULL,
        [EstaSaldada] bit NOT NULL DEFAULT CAST(0 AS bit),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_CuentasBuro] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CuentasBuro_Estatus] CHECK ([Estatus] BETWEEN 1 AND 6),
        CONSTRAINT [CK_CuentasBuro_TipoProducto] CHECK ([TipoProducto] BETWEEN 1 AND 5),
        CONSTRAINT [FK_CuentasBuro_Acreedores_AcreedorId] FOREIGN KEY ([AcreedorId]) REFERENCES [Acreedores] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CuentasBuro_ConsultasBuro_ConsultaBuroId] FOREIGN KEY ([ConsultaBuroId]) REFERENCES [ConsultasBuro] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CuentasBuro_Monedas_MonedaId] FOREIGN KEY ([MonedaId]) REFERENCES [Monedas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CuentasBuro_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CuentasBuro_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [BandasRiesgo] (
        [Id] uniqueidentifier NOT NULL,
        [ModeloScoringId] uniqueidentifier NOT NULL,
        [Nombre] nvarchar(80) NOT NULL,
        [PorcentajeDesde] decimal(9,4) NOT NULL,
        [PorcentajeHasta] decimal(9,4) NOT NULL,
        [Decision] int NOT NULL,
        [Color] nvarchar(20) NULL,
        CONSTRAINT [PK_BandasRiesgo] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BandasRiesgo_Decision] CHECK ([Decision] BETWEEN 1 AND 3),
        CONSTRAINT [CK_BandasRiesgo_Rango] CHECK ([PorcentajeDesde] < [PorcentajeHasta]),
        CONSTRAINT [FK_BandasRiesgo_ModelosScoring_ModeloScoringId] FOREIGN KEY ([ModeloScoringId]) REFERENCES [ModelosScoring] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [GruposIndicador] (
        [Id] uniqueidentifier NOT NULL,
        [ModeloScoringId] uniqueidentifier NOT NULL,
        [Letra] char(1) NOT NULL,
        [PuntajeMaximo] decimal(9,2) NOT NULL,
        [Orden] int NOT NULL,
        [Descripcion] nvarchar(200) NULL,
        CONSTRAINT [PK_GruposIndicador] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_GruposIndicador_Letra] CHECK ([Letra] IN ('A','B','C','D')),
        CONSTRAINT [CK_GruposIndicador_PuntajeMaximo] CHECK ([PuntajeMaximo] > 0),
        CONSTRAINT [FK_GruposIndicador_ModelosScoring_ModeloScoringId] FOREIGN KEY ([ModeloScoringId]) REFERENCES [ModelosScoring] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [CapacidadPago] (
        [Id] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [CondicionCreditoId] uniqueidentifier NOT NULL,
        [PoliticaCreditoId] uniqueidentifier NOT NULL,
        [DestinoCreditoId] int NOT NULL,
        [IngresoGrupo] decimal(18,2) NOT NULL,
        [GastosDeclarados] decimal(18,2) NOT NULL DEFAULT 0.0,
        [CargaInterna] decimal(18,2) NOT NULL DEFAULT 0.0,
        [CargaExterna] decimal(18,2) NOT NULL DEFAULT 0.0,
        [Reintegro] decimal(18,2) NOT NULL DEFAULT 0.0,
        [CapacidadBase] decimal(18,2) NOT NULL,
        [FactorDestinoAplicado] decimal(9,4) NOT NULL DEFAULT 1.0,
        [TopeRatio] decimal(18,2) NOT NULL,
        [TopeResidual] decimal(18,2) NOT NULL,
        [CuotaMaxima] decimal(18,2) NOT NULL,
        [CuotaSolicitada] decimal(18,2) NOT NULL,
        [PorcentajeEndeudamiento] decimal(9,4) NOT NULL,
        [BeneficioConsolidacion] decimal(18,2) NOT NULL DEFAULT 0.0,
        [CabeEnCapacidad] bit NOT NULL,
        [FechaCalculo] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_CapacidadPago] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CapacidadPago_CabeEnCapacidad] CHECK ([CabeEnCapacidad] = CASE WHEN [CuotaSolicitada] <= [CuotaMaxima] THEN 1 ELSE 0 END),
        CONSTRAINT [CK_CapacidadPago_CuotaMaxima] CHECK ([CuotaMaxima] = CASE WHEN [TopeRatio] <= [TopeResidual] THEN [TopeRatio] ELSE [TopeResidual] END),
        CONSTRAINT [FK_CapacidadPago_CondicionesCredito_CondicionCreditoId] FOREIGN KEY ([CondicionCreditoId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CapacidadPago_DestinosCredito_DestinoCreditoId] FOREIGN KEY ([DestinoCreditoId]) REFERENCES [DestinosCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CapacidadPago_PoliticasCredito_PoliticaCreditoId] FOREIGN KEY ([PoliticaCreditoId]) REFERENCES [PoliticasCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CapacidadPago_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CapacidadPago_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CapacidadPago_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [ComportamientoCuenta] (
        [CuentaBuroId] uniqueidentifier NOT NULL,
        [AnioMes] int NOT NULL,
        [Codigo] tinyint NULL,
        CONSTRAINT [PK_ComportamientoCuenta] PRIMARY KEY ([CuentaBuroId], [AnioMes]),
        CONSTRAINT [CK_ComportamientoCuenta_Codigo] CHECK ([Codigo] IS NULL OR [Codigo] BETWEEN 0 AND 7),
        CONSTRAINT [FK_ComportamientoCuenta_CuentasBuro_CuentaBuroId] FOREIGN KEY ([CuentaBuroId]) REFERENCES [CuentasBuro] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [VariablesScoring] (
        [Id] uniqueidentifier NOT NULL,
        [ModeloScoringId] uniqueidentifier NOT NULL,
        [GrupoIndicadorId] uniqueidentifier NOT NULL,
        [OrigenDatoId] int NOT NULL,
        [Codigo] nvarchar(50) NOT NULL,
        [Nombre] nvarchar(150) NOT NULL,
        [Descripcion] nvarchar(300) NULL,
        [PuntajeMaximo] decimal(9,2) NOT NULL,
        [TipoResolucion] int NOT NULL,
        [TipoDato] int NOT NULL,
        [UnidadNatural] nvarchar(30) NULL,
        [ReglaAplicabilidad] int NOT NULL DEFAULT 1,
        [PermiteSobrescritura] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Activa] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Orden] int NOT NULL DEFAULT 0,
        CONSTRAINT [PK_VariablesScoring] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_VariablesScoring_PuntajeMaximo] CHECK ([PuntajeMaximo] > 0),
        CONSTRAINT [CK_VariablesScoring_ReglaAplicabilidad] CHECK ([ReglaAplicabilidad] BETWEEN 1 AND 5),
        CONSTRAINT [CK_VariablesScoring_TipoDato] CHECK ([TipoDato] BETWEEN 1 AND 2),
        CONSTRAINT [CK_VariablesScoring_TipoResolucion] CHECK ([TipoResolucion] BETWEEN 1 AND 2),
        CONSTRAINT [FK_VariablesScoring_GruposIndicador_GrupoIndicadorId] FOREIGN KEY ([GrupoIndicadorId]) REFERENCES [GruposIndicador] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_VariablesScoring_ModelosScoring_ModeloScoringId] FOREIGN KEY ([ModeloScoringId]) REFERENCES [ModelosScoring] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_VariablesScoring_OrigenesDato_OrigenDatoId] FOREIGN KEY ([OrigenDatoId]) REFERENCES [OrigenesDato] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [DeudasConsolidadas] (
        [CapacidadPagoId] uniqueidentifier NOT NULL,
        [CuentaBuroId] uniqueidentifier NOT NULL,
        [CuotaCancelada] decimal(18,2) NOT NULL,
        [BalanceCancelado] decimal(18,2) NOT NULL,
        [EvidenciaDocumentoId] uniqueidentifier NULL,
        CONSTRAINT [PK_DeudasConsolidadas] PRIMARY KEY ([CapacidadPagoId], [CuentaBuroId]),
        CONSTRAINT [FK_DeudasConsolidadas_CapacidadPago_CapacidadPagoId] FOREIGN KEY ([CapacidadPagoId]) REFERENCES [CapacidadPago] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DeudasConsolidadas_CuentasBuro_CuentaBuroId] FOREIGN KEY ([CuentaBuroId]) REFERENCES [CuentasBuro] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeudasConsolidadas_Documentos_EvidenciaDocumentoId] FOREIGN KEY ([EvidenciaDocumentoId]) REFERENCES [Documentos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [Evaluaciones] (
        [Id] uniqueidentifier NOT NULL,
        [NumeroEvaluacion] nvarchar(20) NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [ModeloScoringId] uniqueidentifier NOT NULL,
        [PoliticaCreditoId] uniqueidentifier NOT NULL,
        [CapacidadPagoId] uniqueidentifier NULL,
        [ConsultaBuroId] uniqueidentifier NULL,
        [BandaRiesgoId] uniqueidentifier NULL,
        [Estado] int NOT NULL DEFAULT 1,
        [PuntajeObtenido] decimal(9,2) NOT NULL DEFAULT 0.0,
        [MaximoAplicable] decimal(9,2) NOT NULL DEFAULT 0.0,
        [Porcentaje] decimal(9,4) NOT NULL DEFAULT 0.0,
        [VariablesResueltas] int NOT NULL DEFAULT 0,
        [VariablesAplicables] int NOT NULL DEFAULT 0,
        [Aprobado] bit NOT NULL DEFAULT CAST(0 AS bit),
        [PermiteAprobacionAutomatica] bit NOT NULL DEFAULT CAST(0 AS bit),
        [AnalistaId] uniqueidentifier NOT NULL,
        [FechaApertura] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [FechaCierre] datetime2 NULL,
        [Observaciones] nvarchar(1000) NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Evaluaciones] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Evaluaciones_Estado] CHECK ([Estado] BETWEEN 1 AND 3),
        CONSTRAINT [CK_Evaluaciones_Porcentaje] CHECK ([Porcentaje] BETWEEN 0 AND 100),
        CONSTRAINT [FK_Evaluaciones_BandasRiesgo_BandaRiesgoId] FOREIGN KEY ([BandaRiesgoId]) REFERENCES [BandasRiesgo] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Evaluaciones_CapacidadPago_CapacidadPagoId] FOREIGN KEY ([CapacidadPagoId]) REFERENCES [CapacidadPago] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Evaluaciones_ConsultasBuro_ConsultaBuroId] FOREIGN KEY ([ConsultaBuroId]) REFERENCES [ConsultasBuro] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Evaluaciones_ModelosScoring_ModeloScoringId] FOREIGN KEY ([ModeloScoringId]) REFERENCES [ModelosScoring] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Evaluaciones_PoliticasCredito_PoliticaCreditoId] FOREIGN KEY ([PoliticaCreditoId]) REFERENCES [PoliticasCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Evaluaciones_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Evaluaciones_Usuarios_AnalistaId] FOREIGN KEY ([AnalistaId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Evaluaciones_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Evaluaciones_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [TramosScoring] (
        [Id] uniqueidentifier NOT NULL,
        [VariableScoringId] uniqueidentifier NOT NULL,
        [Tipo] int NOT NULL,
        [LimiteInferior] decimal(18,4) NULL,
        [LimiteSuperior] decimal(18,4) NULL,
        [ValorCategorico] nvarchar(100) NULL,
        [Etiqueta] nvarchar(100) NOT NULL,
        [Puntaje] decimal(9,2) NOT NULL,
        [Orden] int NOT NULL DEFAULT 0,
        CONSTRAINT [PK_TramosScoring] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_TramosScoring_Puntaje] CHECK ([Puntaje] >= 0),
        CONSTRAINT [CK_TramosScoring_Rango] CHECK ([Tipo] = 2 OR [LimiteSuperior] IS NULL OR [LimiteInferior] < [LimiteSuperior]),
        CONSTRAINT [CK_TramosScoring_Tipo] CHECK ([Tipo] BETWEEN 1 AND 2),
        CONSTRAINT [FK_TramosScoring_VariablesScoring_VariableScoringId] FOREIGN KEY ([VariableScoringId]) REFERENCES [VariablesScoring] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [DetallesEvaluacion] (
        [Id] uniqueidentifier NOT NULL,
        [EvaluacionId] uniqueidentifier NOT NULL,
        [VariableScoringId] uniqueidentifier NOT NULL,
        [TramoScoringId] uniqueidentifier NULL,
        [EstadoResolucion] int NOT NULL,
        [ValorCrudo] nvarchar(200) NULL,
        [ValorFormateado] nvarchar(200) NULL,
        [EtiquetaTramo] nvarchar(100) NULL,
        [PuntajeObtenido] decimal(9,2) NOT NULL DEFAULT 0.0,
        [PuntajeMaximo] decimal(9,2) NOT NULL,
        [MotivoNoAplica] nvarchar(200) NULL,
        [JustificacionCalculo] nvarchar(300) NULL,
        [FueSobrescrito] bit NOT NULL DEFAULT CAST(0 AS bit),
        [EsManual] bit NOT NULL DEFAULT CAST(0 AS bit),
        CONSTRAINT [PK_DetallesEvaluacion] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DetallesEvaluacion_Estado] CHECK ([EstadoResolucion] BETWEEN 1 AND 4),
        CONSTRAINT [CK_DetallesEvaluacion_NoAplicaSinPuntaje] CHECK ([EstadoResolucion] <> 3 OR [PuntajeObtenido] = 0),
        CONSTRAINT [FK_DetallesEvaluacion_Evaluaciones_EvaluacionId] FOREIGN KEY ([EvaluacionId]) REFERENCES [Evaluaciones] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DetallesEvaluacion_TramosScoring_TramoScoringId] FOREIGN KEY ([TramoScoringId]) REFERENCES [TramosScoring] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DetallesEvaluacion_VariablesScoring_VariableScoringId] FOREIGN KEY ([VariableScoringId]) REFERENCES [VariablesScoring] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE TABLE [SobrescriturasEvaluacion] (
        [Id] uniqueidentifier NOT NULL,
        [DetalleEvaluacionId] uniqueidentifier NOT NULL,
        [TramoOriginalId] uniqueidentifier NULL,
        [TramoAsignadoId] uniqueidentifier NOT NULL,
        [PuntajeOriginal] decimal(9,2) NOT NULL,
        [PuntajeAsignado] decimal(9,2) NOT NULL,
        [UsuarioId] uniqueidentifier NOT NULL,
        [Justificacion] nvarchar(500) NOT NULL,
        [FechaSobrescritura] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_SobrescriturasEvaluacion] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Sobrescrituras_Justificacion] CHECK (LEN(LTRIM(RTRIM([Justificacion]))) > 0),
        CONSTRAINT [FK_SobrescriturasEvaluacion_DetallesEvaluacion_DetalleEvaluacionId] FOREIGN KEY ([DetalleEvaluacionId]) REFERENCES [DetallesEvaluacion] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SobrescriturasEvaluacion_TramosScoring_TramoAsignadoId] FOREIGN KEY ([TramoAsignadoId]) REFERENCES [TramosScoring] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SobrescriturasEvaluacion_TramosScoring_TramoOriginalId] FOREIGN KEY ([TramoOriginalId]) REFERENCES [TramosScoring] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SobrescriturasEvaluacion_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_BandasRiesgo_ModeloScoringId] ON [BandasRiesgo] ([ModeloScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CapacidadPago_CondicionCreditoId] ON [CapacidadPago] ([CondicionCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CapacidadPago_DestinoCreditoId] ON [CapacidadPago] ([DestinoCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CapacidadPago_FechaCalculo] ON [CapacidadPago] ([FechaCalculo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CapacidadPago_PoliticaCreditoId] ON [CapacidadPago] ([PoliticaCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CapacidadPago_SolicitudId] ON [CapacidadPago] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CapacidadPago_UsuarioCreacionId] ON [CapacidadPago] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CapacidadPago_UsuarioModificacionId] ON [CapacidadPago] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_ClienteId] ON [ConsultasBuro] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_ConsentimientoId] ON [ConsultasBuro] ([ConsentimientoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_FechaConsulta] ON [ConsultasBuro] ([FechaConsulta]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_MonedaLocalId] ON [ConsultasBuro] ([MonedaLocalId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_Proveedor] ON [ConsultasBuro] ([Proveedor]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_SolicitudId] ON [ConsultasBuro] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_UsuarioCreacionId] ON [ConsultasBuro] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ConsultasBuro_UsuarioModificacionId] ON [ConsultasBuro] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_AcreedorId] ON [CuentasBuro] ([AcreedorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_ConsultaBuroId] ON [CuentasBuro] ([ConsultaBuroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_Estatus] ON [CuentasBuro] ([Estatus]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_FechaApertura] ON [CuentasBuro] ([FechaApertura]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_MonedaId] ON [CuentasBuro] ([MonedaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_TipoProducto] ON [CuentasBuro] ([TipoProducto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_UsuarioCreacionId] ON [CuentasBuro] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_CuentasBuro_UsuarioModificacionId] ON [CuentasBuro] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_DetallesEvaluacion_EvaluacionId] ON [DetallesEvaluacion] ([EvaluacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DetallesEvaluacion_EvaluacionId_VariableScoringId] ON [DetallesEvaluacion] ([EvaluacionId], [VariableScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_DetallesEvaluacion_FueSobrescrito] ON [DetallesEvaluacion] ([FueSobrescrito]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_DetallesEvaluacion_TramoScoringId] ON [DetallesEvaluacion] ([TramoScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_DetallesEvaluacion_VariableScoringId] ON [DetallesEvaluacion] ([VariableScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_DeudasConsolidadas_CuentaBuroId] ON [DeudasConsolidadas] ([CuentaBuroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_DeudasConsolidadas_EvidenciaDocumentoId] ON [DeudasConsolidadas] ([EvidenciaDocumentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_AnalistaId] ON [Evaluaciones] ([AnalistaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_BandaRiesgoId] ON [Evaluaciones] ([BandaRiesgoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_CapacidadPagoId] ON [Evaluaciones] ([CapacidadPagoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_ConsultaBuroId] ON [Evaluaciones] ([ConsultaBuroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_Estado] ON [Evaluaciones] ([Estado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_FechaApertura] ON [Evaluaciones] ([FechaApertura]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_ModeloScoringId] ON [Evaluaciones] ([ModeloScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Evaluaciones_NumeroEvaluacion] ON [Evaluaciones] ([NumeroEvaluacion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_PoliticaCreditoId] ON [Evaluaciones] ([PoliticaCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_Porcentaje] ON [Evaluaciones] ([Porcentaje]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_SolicitudId] ON [Evaluaciones] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_UsuarioCreacionId] ON [Evaluaciones] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_Evaluaciones_UsuarioModificacionId] ON [Evaluaciones] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_GruposIndicador_ModeloScoringId] ON [GruposIndicador] ([ModeloScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE UNIQUE INDEX [IX_GruposIndicador_ModeloScoringId_Letra] ON [GruposIndicador] ([ModeloScoringId], [Letra]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ModelosScoring_NumeroVersion] ON [ModelosScoring] ([NumeroVersion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ModelosScoring_UsuarioCreacionId] ON [ModelosScoring] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_ModelosScoring_UsuarioModificacionId] ON [ModelosScoring] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_ModelosScoring_EsVigente] ON [ModelosScoring] ([EsVigente]) WHERE [EsVigente] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_PoliticasCredito_FechaVigenciaDesde] ON [PoliticasCredito] ([FechaVigenciaDesde]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PoliticasCredito_NumeroVersion] ON [PoliticasCredito] ([NumeroVersion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_PoliticasCredito_UsuarioCreacionId] ON [PoliticasCredito] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_PoliticasCredito_UsuarioModificacionId] ON [PoliticasCredito] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_PoliticasCredito_EsVigente] ON [PoliticasCredito] ([EsVigente]) WHERE [EsVigente] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_SobrescriturasEvaluacion_DetalleEvaluacionId] ON [SobrescriturasEvaluacion] ([DetalleEvaluacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_SobrescriturasEvaluacion_FechaSobrescritura] ON [SobrescriturasEvaluacion] ([FechaSobrescritura]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_SobrescriturasEvaluacion_TramoAsignadoId] ON [SobrescriturasEvaluacion] ([TramoAsignadoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_SobrescriturasEvaluacion_TramoOriginalId] ON [SobrescriturasEvaluacion] ([TramoOriginalId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_SobrescriturasEvaluacion_UsuarioId] ON [SobrescriturasEvaluacion] ([UsuarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_TramosScoring_VariableScoringId] ON [TramosScoring] ([VariableScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_VariablesScoring_Activa] ON [VariablesScoring] ([Activa]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_VariablesScoring_GrupoIndicadorId] ON [VariablesScoring] ([GrupoIndicadorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_VariablesScoring_ModeloScoringId] ON [VariablesScoring] ([ModeloScoringId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE UNIQUE INDEX [IX_VariablesScoring_ModeloScoringId_Codigo] ON [VariablesScoring] ([ModeloScoringId], [Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    CREATE INDEX [IX_VariablesScoring_OrigenDatoId] ON [VariablesScoring] ([OrigenDatoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN

    CREATE TRIGGER dbo.TR_DeudasConsolidadas_ValidarConsulta
    ON dbo.DeudasConsolidadas
    AFTER INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;

        IF EXISTS (
            SELECT 1
            FROM inserted i
            JOIN dbo.CapacidadPago cp ON cp.Id = i.CapacidadPagoId
            JOIN dbo.CuentasBuro cb ON cb.Id = i.CuentaBuroId
            JOIN dbo.ConsultasBuro consulta ON consulta.Id = cb.ConsultaBuroId
            WHERE consulta.SolicitudId <> cp.SolicitudId
        )
        BEGIN
            RAISERROR ('DeudasConsolidadas: la cuenta del buro debe pertenecer a la consulta de la misma solicitud.', 16, 1);
            ROLLBACK TRANSACTION;
        END
    END;

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810035400_Fase1_ModulosFGH'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260810035400_Fase1_ModulosFGH', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE TABLE [Prestamos] (
        [Id] uniqueidentifier NOT NULL,
        [NumeroPrestamo] nvarchar(20) NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [CondicionCreditoId] uniqueidentifier NOT NULL,
        [MontoDesembolsado] decimal(18,2) NOT NULL,
        [MontoNetoDesembolsado] decimal(18,2) NOT NULL,
        [FechaDesembolso] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [MetodoDesembolso] int NOT NULL,
        [CuentaDestino] nvarchar(50) NULL,
        [SaldoCapital] decimal(18,2) NOT NULL,
        [DiasMoraActual] int NOT NULL DEFAULT 0,
        [Estado] int NOT NULL DEFAULT 1,
        [UsuarioDesembolsoId] uniqueidentifier NOT NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Prestamos] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Prestamos_Estado] CHECK ([Estado] BETWEEN 1 AND 4),
        CONSTRAINT [CK_Prestamos_MetodoDesembolso] CHECK ([MetodoDesembolso] BETWEEN 1 AND 3),
        CONSTRAINT [FK_Prestamos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestamos_CondicionesCredito_CondicionCreditoId] FOREIGN KEY ([CondicionCreditoId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestamos_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestamos_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestamos_Usuarios_UsuarioDesembolsoId] FOREIGN KEY ([UsuarioDesembolsoId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestamos_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE TABLE [PropuestasCredito] (
        [Id] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [EvaluacionId] uniqueidentifier NOT NULL,
        [CondicionSolicitadaId] uniqueidentifier NOT NULL,
        [CondicionRecomendadaId] uniqueidentifier NULL,
        [CondicionAprobadaId] uniqueidentifier NULL,
        [MotivoRecomendacion] nvarchar(200) NULL,
        [RespuestaAnalista] int NOT NULL DEFAULT 0,
        [FechaPropuesta] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_PropuestasCredito] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PropuestasCredito_RespuestaAnalista] CHECK ([RespuestaAnalista] BETWEEN 0 AND 3),
        CONSTRAINT [FK_PropuestasCredito_CondicionesCredito_CondicionAprobadaId] FOREIGN KEY ([CondicionAprobadaId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PropuestasCredito_CondicionesCredito_CondicionRecomendadaId] FOREIGN KEY ([CondicionRecomendadaId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PropuestasCredito_CondicionesCredito_CondicionSolicitadaId] FOREIGN KEY ([CondicionSolicitadaId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PropuestasCredito_Evaluaciones_EvaluacionId] FOREIGN KEY ([EvaluacionId]) REFERENCES [Evaluaciones] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PropuestasCredito_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PropuestasCredito_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PropuestasCredito_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE TABLE [ValidacionesGarantia] (
        [Id] uniqueidentifier NOT NULL,
        [SolicitudId] uniqueidentifier NOT NULL,
        [GarantiaId] uniqueidentifier NOT NULL,
        [Existe] bit NOT NULL DEFAULT CAST(0 AS bit),
        [TasacionVigente] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CubreMonto] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DocumentacionCompleta] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Aprobada] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Observaciones] nvarchar(500) NULL,
        [UsuarioValidacionId] uniqueidentifier NULL,
        [FechaValidacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_ValidacionesGarantia] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ValidacionesGarantia_Aprobada] CHECK ([Aprobada] = CASE WHEN [Existe] = 1 AND [TasacionVigente] = 1 AND [CubreMonto] = 1 AND [DocumentacionCompleta] = 1 THEN 1 ELSE 0 END),
        CONSTRAINT [FK_ValidacionesGarantia_Garantias_GarantiaId] FOREIGN KEY ([GarantiaId]) REFERENCES [Garantias] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ValidacionesGarantia_Solicitudes_SolicitudId] FOREIGN KEY ([SolicitudId]) REFERENCES [Solicitudes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ValidacionesGarantia_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ValidacionesGarantia_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ValidacionesGarantia_Usuarios_UsuarioValidacionId] FOREIGN KEY ([UsuarioValidacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE TABLE [Cuotas] (
        [Id] uniqueidentifier NOT NULL,
        [PrestamoId] uniqueidentifier NOT NULL,
        [Numero] int NOT NULL,
        [FechaVencimiento] date NOT NULL,
        [Capital] decimal(18,2) NOT NULL,
        [Interes] decimal(18,2) NOT NULL,
        [Seguro] decimal(18,2) NOT NULL DEFAULT 0.0,
        [Mora] decimal(18,2) NOT NULL DEFAULT 0.0,
        [CuotaTotal] decimal(18,2) NOT NULL,
        [MontoPagado] decimal(18,2) NOT NULL DEFAULT 0.0,
        [SaldoPendiente] decimal(18,2) NOT NULL,
        [FechaPago] datetime2 NULL,
        [Estado] int NOT NULL DEFAULT 1,
        CONSTRAINT [PK_Cuotas] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Cuotas_Estado] CHECK ([Estado] BETWEEN 1 AND 4),
        CONSTRAINT [FK_Cuotas_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE TABLE [NotasPrestamo] (
        [Id] uniqueidentifier NOT NULL,
        [PrestamoId] uniqueidentifier NOT NULL,
        [Tipo] int NOT NULL,
        [Fecha] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [Monto] decimal(18,2) NOT NULL,
        [Concepto] nvarchar(200) NOT NULL,
        [Referencia] nvarchar(80) NULL,
        [UsuarioAutorizaId] uniqueidentifier NULL,
        CONSTRAINT [PK_NotasPrestamo] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_NotasPrestamo_Monto] CHECK ([Monto] > 0),
        CONSTRAINT [CK_NotasPrestamo_Tipo] CHECK ([Tipo] BETWEEN 1 AND 3),
        CONSTRAINT [FK_NotasPrestamo_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_NotasPrestamo_Usuarios_UsuarioAutorizaId] FOREIGN KEY ([UsuarioAutorizaId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE TABLE [Pagos] (
        [Id] uniqueidentifier NOT NULL,
        [PrestamoId] uniqueidentifier NOT NULL,
        [Fecha] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [Monto] decimal(18,2) NOT NULL,
        [MetodoPago] int NOT NULL,
        [Referencia] nvarchar(80) NULL,
        [UsuarioRegistroId] uniqueidentifier NULL,
        CONSTRAINT [PK_Pagos] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Pagos_MetodoPago] CHECK ([MetodoPago] BETWEEN 1 AND 5),
        CONSTRAINT [CK_Pagos_Monto] CHECK ([Monto] > 0),
        CONSTRAINT [FK_Pagos_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Pagos_Usuarios_UsuarioRegistroId] FOREIGN KEY ([UsuarioRegistroId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE TABLE [PagosCuotas] (
        [PagoId] uniqueidentifier NOT NULL,
        [CuotaId] uniqueidentifier NOT NULL,
        [MontoAplicado] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_PagosCuotas] PRIMARY KEY ([PagoId], [CuotaId]),
        CONSTRAINT [CK_PagosCuotas_MontoAplicado] CHECK ([MontoAplicado] > 0),
        CONSTRAINT [FK_PagosCuotas_Cuotas_CuotaId] FOREIGN KEY ([CuotaId]) REFERENCES [Cuotas] ([Id]),
        CONSTRAINT [FK_PagosCuotas_Pagos_PagoId] FOREIGN KEY ([PagoId]) REFERENCES [Pagos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Garantias_PrestamoId] ON [Garantias] ([PrestamoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Cuotas_Estado] ON [Cuotas] ([Estado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Cuotas_FechaVencimiento] ON [Cuotas] ([FechaVencimiento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Cuotas_PrestamoId] ON [Cuotas] ([PrestamoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cuotas_PrestamoId_Numero] ON [Cuotas] ([PrestamoId], [Numero]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_NotasPrestamo_Fecha] ON [NotasPrestamo] ([Fecha]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_NotasPrestamo_PrestamoId] ON [NotasPrestamo] ([PrestamoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_NotasPrestamo_UsuarioAutorizaId] ON [NotasPrestamo] ([UsuarioAutorizaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Pagos_Fecha] ON [Pagos] ([Fecha]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Pagos_PrestamoId] ON [Pagos] ([PrestamoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Pagos_UsuarioRegistroId] ON [Pagos] ([UsuarioRegistroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PagosCuotas_CuotaId] ON [PagosCuotas] ([CuotaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_ClienteId] ON [Prestamos] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_CondicionCreditoId] ON [Prestamos] ([CondicionCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_DiasMoraActual] ON [Prestamos] ([DiasMoraActual]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_Estado] ON [Prestamos] ([Estado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_FechaDesembolso] ON [Prestamos] ([FechaDesembolso]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Prestamos_NumeroPrestamo] ON [Prestamos] ([NumeroPrestamo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_SaldoCapital] ON [Prestamos] ([SaldoCapital]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Prestamos_SolicitudId] ON [Prestamos] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_UsuarioCreacionId] ON [Prestamos] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_UsuarioDesembolsoId] ON [Prestamos] ([UsuarioDesembolsoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_Prestamos_UsuarioModificacionId] ON [Prestamos] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_CondicionAprobadaId] ON [PropuestasCredito] ([CondicionAprobadaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_CondicionRecomendadaId] ON [PropuestasCredito] ([CondicionRecomendadaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_CondicionSolicitadaId] ON [PropuestasCredito] ([CondicionSolicitadaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_EvaluacionId] ON [PropuestasCredito] ([EvaluacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_FechaPropuesta] ON [PropuestasCredito] ([FechaPropuesta]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_SolicitudId] ON [PropuestasCredito] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_UsuarioCreacionId] ON [PropuestasCredito] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_PropuestasCredito_UsuarioModificacionId] ON [PropuestasCredito] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_ValidacionesGarantia_Aprobada] ON [ValidacionesGarantia] ([Aprobada]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_ValidacionesGarantia_GarantiaId] ON [ValidacionesGarantia] ([GarantiaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_ValidacionesGarantia_SolicitudId] ON [ValidacionesGarantia] ([SolicitudId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_ValidacionesGarantia_UsuarioCreacionId] ON [ValidacionesGarantia] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_ValidacionesGarantia_UsuarioModificacionId] ON [ValidacionesGarantia] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    CREATE INDEX [IX_ValidacionesGarantia_UsuarioValidacionId] ON [ValidacionesGarantia] ([UsuarioValidacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    ALTER TABLE [Garantias] ADD CONSTRAINT [FK_Garantias_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040143_Fase1_ModulosIJ_Final'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260810040143_Fase1_ModulosIJ_Final', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040723_Fase1_CorreccionChecksClientes'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_Estado] CHECK ([Estado] BETWEEN 1 AND 3)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040723_Fase1_CorreccionChecksClientes'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_EstadoCivil] CHECK ([EstadoCivil] BETWEEN 1 AND 5)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040723_Fase1_CorreccionChecksClientes'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_Sexo] CHECK ([Sexo] BETWEEN 1 AND 2)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040723_Fase1_CorreccionChecksClientes'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_TipoDocumento] CHECK ([TipoDocumento] BETWEEN 1 AND 3)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810040723_Fase1_CorreccionChecksClientes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260810040723_Fase1_CorreccionChecksClientes', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsInterno', N'Nombre', N'TipoInstitucion') AND [object_id] = OBJECT_ID(N'[Acreedores]'))
        SET IDENTITY_INSERT [Acreedores] ON;
    EXEC(N'INSERT INTO [Acreedores] ([Id], [Activo], [Codigo], [EsInterno], [Nombre], [TipoInstitucion])
    VALUES (1, CAST(1 AS bit), N''COOP_PROPIA'', CAST(1 AS bit), N''Cooperativa (institución propia)'', N''Cooperativa'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsInterno', N'Nombre', N'TipoInstitucion') AND [object_id] = OBJECT_ID(N'[Acreedores]'))
        SET IDENTITY_INSERT [Acreedores] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'TipoInstitucion') AND [object_id] = OBJECT_ID(N'[Acreedores]'))
        SET IDENTITY_INSERT [Acreedores] ON;
    EXEC(N'INSERT INTO [Acreedores] ([Id], [Activo], [Codigo], [Nombre], [TipoInstitucion])
    VALUES (2, CAST(1 AS bit), N''BANRESERVAS'', N''Banco de Reservas de la República Dominicana'', N''Banco Múltiple''),
    (3, CAST(1 AS bit), N''POPULAR'', N''Banco Popular Dominicano'', N''Banco Múltiple''),
    (4, CAST(1 AS bit), N''BHD'', N''Banco BHD'', N''Banco Múltiple''),
    (5, CAST(1 AS bit), N''SCOTIABANK'', N''Scotiabank República Dominicana'', N''Banco Múltiple''),
    (6, CAST(1 AS bit), N''SANTA_CRUZ'', N''Banco Santa Cruz'', N''Banco Múltiple''),
    (7, CAST(1 AS bit), N''APAP'', N''Asociación Popular de Ahorros y Préstamos'', N''Asociación de Ahorros y Préstamos''),
    (8, CAST(1 AS bit), N''ADEMI'', N''Banco ADEMI'', N''Banco Múltiple''),
    (9, CAST(1 AS bit), N''CLARO'', N''Claro (Compañía Dominicana de Teléfonos)'', N''Telecomunicaciones''),
    (10, CAST(1 AS bit), N''ALTICE'', N''Altice Dominicana'', N''Telecomunicaciones'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'TipoInstitucion') AND [object_id] = OBJECT_ID(N'[Acreedores]'))
        SET IDENTITY_INSERT [Acreedores] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'DiasMoraDesde', N'DiasMoraHasta', N'Nombre', N'PorcentajeProvision') AND [object_id] = OBJECT_ID(N'[ClasificacionesPrestamo]'))
        SET IDENTITY_INSERT [ClasificacionesPrestamo] ON;
    EXEC(N'INSERT INTO [ClasificacionesPrestamo] ([Id], [Activo], [Codigo], [DiasMoraDesde], [DiasMoraHasta], [Nombre], [PorcentajeProvision])
    VALUES (1, CAST(1 AS bit), N''A'', 0, 30, N''Normal'', 1.0),
    (2, CAST(1 AS bit), N''B'', 31, 60, N''Mención especial'', 5.0),
    (3, CAST(1 AS bit), N''C'', 61, 90, N''Subnormal'', 20.0),
    (4, CAST(1 AS bit), N''D'', 91, 180, N''Dudoso cobro'', 50.0),
    (5, CAST(1 AS bit), N''E'', 181, NULL, N''Pérdida'', 100.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'DiasMoraDesde', N'DiasMoraHasta', N'Nombre', N'PorcentajeProvision') AND [object_id] = OBJECT_ID(N'[ClasificacionesPrestamo]'))
        SET IDENTITY_INSERT [ClasificacionesPrestamo] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'Nombre', N'PermiteReintegro', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [Codigo], [FactorCapacidad], [Nombre], [PermiteReintegro], [PuntajeScoring])
    VALUES (1, CAST(1 AS bit), N''CONSOLIDACION'', 1.0, N''Consolidación de deudas'', CAST(1 AS bit), 4.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'Nombre', N'PermiteReintegro', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeAprecia', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso', N'RequiereGarantia', N'SirveComoGarantia') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [BienSeAprecia], [Codigo], [FactorCapacidad], [Nombre], [PuntajeScoring], [RequiereEvidenciaUso], [RequiereGarantia], [SirveComoGarantia])
    VALUES (2, CAST(1 AS bit), CAST(1 AS bit), N''SOLAR'', 1.05, N''Adquisición de solar / terreno'', 4.0, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeAprecia', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso', N'RequiereGarantia', N'SirveComoGarantia') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeAprecia', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso', N'RequiereGarantia', N'RequiereSeguro', N'SirveComoGarantia') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [BienSeAprecia], [Codigo], [FactorCapacidad], [Nombre], [PuntajeScoring], [RequiereEvidenciaUso], [RequiereGarantia], [RequiereSeguro], [SirveComoGarantia])
    VALUES (3, CAST(1 AS bit), CAST(1 AS bit), N''VIVIENDA'', 1.05, N''Adquisición de vivienda'', 4.0, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeAprecia', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso', N'RequiereGarantia', N'RequiereSeguro', N'SirveComoGarantia') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeAprecia', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [BienSeAprecia], [Codigo], [FactorCapacidad], [Nombre], [PuntajeScoring], [RequiereEvidenciaUso])
    VALUES (4, CAST(1 AS bit), CAST(1 AS bit), N''REMODELACION'', 1.0, N''Remodelación / mejora de vivienda'', 3.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeAprecia', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsProductivo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [Codigo], [EsProductivo], [FactorCapacidad], [Nombre], [PuntajeScoring], [RequiereEvidenciaUso])
    VALUES (5, CAST(1 AS bit), N''NEGOCIO'', CAST(1 AS bit), 1.05, N''Negocio / capital de trabajo'', 3.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsProductivo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [Codigo], [FactorCapacidad], [Nombre], [PuntajeScoring], [RequiereEvidenciaUso])
    VALUES (6, CAST(1 AS bit), N''EDUCACION'', 1.0, N''Educación'', 3.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [Codigo], [FactorCapacidad], [Nombre], [PuntajeScoring])
    VALUES (7, CAST(1 AS bit), N''SALUD'', 1.0, N''Salud / emergencia'', 3.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'GeneraGastosRecurrentes', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso', N'RequiereGarantia', N'RequiereSeguro', N'RiesgoDeterioro', N'SirveComoGarantia') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [Codigo], [FactorCapacidad], [GeneraGastosRecurrentes], [Nombre], [PuntajeScoring], [RequiereEvidenciaUso], [RequiereGarantia], [RequiereSeguro], [RiesgoDeterioro], [SirveComoGarantia])
    VALUES (8, CAST(1 AS bit), N''VEHICULO'', 0.95, CAST(1 AS bit), N''Vehículo'', 2.0, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FactorCapacidad', N'GeneraGastosRecurrentes', N'Nombre', N'PuntajeScoring', N'RequiereEvidenciaUso', N'RequiereGarantia', N'RequiereSeguro', N'RiesgoDeterioro', N'SirveComoGarantia') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeConsume', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [BienSeConsume], [Codigo], [FactorCapacidad], [Nombre], [PuntajeScoring])
    VALUES (9, CAST(1 AS bit), CAST(1 AS bit), N''CONSUMO'', 0.95, N''Consumo / gastos personales'', 1.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeConsume', N'Codigo', N'FactorCapacidad', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeConsume', N'Codigo', N'EsDiscrecional', N'FactorCapacidad', N'Nombre') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] ON;
    EXEC(N'INSERT INTO [DestinosCredito] ([Id], [Activo], [BienSeConsume], [Codigo], [EsDiscrecional], [FactorCapacidad], [Nombre])
    VALUES (10, CAST(1 AS bit), CAST(1 AS bit), N''VIAJE'', CAST(1 AS bit), 0.92, N''Viaje / vacaciones'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BienSeConsume', N'Codigo', N'EsDiscrecional', N'FactorCapacidad', N'Nombre') AND [object_id] = OBJECT_ID(N'[DestinosCredito]'))
        SET IDENTITY_INSERT [DestinosCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'CoberturaMinima', N'Codigo', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[GruposGarantia]'))
        SET IDENTITY_INSERT [GruposGarantia] ON;
    EXEC(N'INSERT INTO [GruposGarantia] ([Id], [Activo], [CoberturaMinima], [Codigo], [Nombre], [PuntajeScoring])
    VALUES (1, CAST(1 AS bit), 1.3, N''BIENES_RAICES'', N''Bienes raíces'', 3.0),
    (2, CAST(1 AS bit), 1.0, N''DEPOSITO_PIGNORADO'', N''Depósito pignorado'', 3.0),
    (3, CAST(1 AS bit), 1.2, N''VEHICULOS'', N''Vehículos'', 2.0),
    (4, CAST(1 AS bit), 1.5, N''OTRAS'', N''Otras garantías prendarias'', 1.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'CoberturaMinima', N'Codigo', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[GruposGarantia]'))
        SET IDENTITY_INSERT [GruposGarantia] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsLocal', N'Nombre', N'Simbolo') AND [object_id] = OBJECT_ID(N'[Monedas]'))
        SET IDENTITY_INSERT [Monedas] ON;
    EXEC(N'INSERT INTO [Monedas] ([Id], [Activo], [Codigo], [EsLocal], [Nombre], [Simbolo])
    VALUES (1, CAST(1 AS bit), N''DOP'', CAST(1 AS bit), N''Peso dominicano'', N''RD$'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsLocal', N'Nombre', N'Simbolo') AND [object_id] = OBJECT_ID(N'[Monedas]'))
        SET IDENTITY_INSERT [Monedas] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'Simbolo') AND [object_id] = OBJECT_ID(N'[Monedas]'))
        SET IDENTITY_INSERT [Monedas] ON;
    EXEC(N'INSERT INTO [Monedas] ([Id], [Activo], [Codigo], [Nombre], [Simbolo])
    VALUES (2, CAST(1 AS bit), N''USD'', N''Dólar estadounidense'', N''US$'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'Simbolo') AND [object_id] = OBJECT_ID(N'[Monedas]'))
        SET IDENTITY_INSERT [Monedas] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BloqueaEvaluacion', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] ON;
    EXEC(N'INSERT INTO [OrigenesDato] ([Id], [Activo], [BloqueaEvaluacion], [Codigo], [Descripcion], [Nombre])
    VALUES (1, CAST(1 AS bit), CAST(1 AS bit), N''EXPEDIENTE'', N''Datos KYC del socio. Sin expediente completo no se evalúa.'', N''Expediente del socio'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BloqueaEvaluacion', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] ON;
    EXEC(N'INSERT INTO [OrigenesDato] ([Id], [Activo], [Codigo], [Descripcion], [Nombre])
    VALUES (2, CAST(1 AS bit), N''CORE'', N''Historial interno de préstamos y cuotas. Si no hay historial, se lee como "sin historial".'', N''Core financiero'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BloqueaEvaluacion', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] ON;
    EXEC(N'INSERT INTO [OrigenesDato] ([Id], [Activo], [BloqueaEvaluacion], [Codigo], [Descripcion], [Nombre])
    VALUES (3, CAST(1 AS bit), CAST(1 AS bit), N''BURO'', N''Consulta a DataCrédito. Sin consulta vigente no se evalúa.'', N''Buró de crédito''),
    (4, CAST(1 AS bit), CAST(1 AS bit), N''SOLICITUD'', N''Lo que pide el socio: monto, plazo, finalidad.'', N''Solicitud de crédito'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BloqueaEvaluacion', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] ON;
    EXEC(N'INSERT INTO [OrigenesDato] ([Id], [Activo], [Codigo], [Descripcion], [Nombre])
    VALUES (5, CAST(1 AS bit), N''GARANTIA'', N''Grupo de garantía asignado a la solicitud. Bloquea sólo si el producto exige garantía (condición evaluada por el motor, no por este flag).'', N''Garantía'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[OrigenesDato]'))
        SET IDENTITY_INSERT [OrigenesDato] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] ON;
    EXEC(N'INSERT INTO [Permisos] ([Id], [Activo], [Codigo], [Descripcion], [Modulo], [Nombre])
    VALUES (1, CAST(1 AS bit), N''Evaluacion.Ver'', NULL, N''Evaluacion'', N''Ver evaluaciones''),
    (2, CAST(1 AS bit), N''Evaluacion.Evaluar'', NULL, N''Evaluacion'', N''Evaluar solicitudes''),
    (3, CAST(1 AS bit), N''Evaluacion.Sobrescribir'', NULL, N''Evaluacion'', N''Sobrescribir evaluación''),
    (4, CAST(1 AS bit), N''Evaluacion.Decidir'', NULL, N''Evaluacion'', N''Decidir sobre una solicitud''),
    (5, CAST(1 AS bit), N''Modelo.Configurar'', NULL, N''Modelo'', N''Configurar modelo de scoring''),
    (6, CAST(1 AS bit), N''Buro.Consultar'', NULL, N''Buro'', N''Consultar buró de crédito''),
    (7, CAST(1 AS bit), N''Desembolso.Autorizar'', NULL, N''Desembolso'', N''Autorizar desembolso''),
    (8, CAST(1 AS bit), N''Catalogos.Administrar'', NULL, N''Catalogos'', N''Administrar catálogos''),
    (9, CAST(1 AS bit), N''Usuarios.Administrar'', NULL, N''Usuarios'', N''Administrar usuarios'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Provincias]'))
        SET IDENTITY_INSERT [Provincias] ON;
    EXEC(N'INSERT INTO [Provincias] ([Id], [Activo], [Codigo], [Nombre])
    VALUES (1, CAST(1 AS bit), N''01'', N''Distrito Nacional''),
    (2, CAST(1 AS bit), N''32'', N''Santo Domingo''),
    (3, CAST(1 AS bit), N''25'', N''Santiago''),
    (4, CAST(1 AS bit), N''13'', N''La Vega''),
    (5, CAST(1 AS bit), N''18'', N''Puerto Plata''),
    (6, CAST(1 AS bit), N''22'', N''San Cristóbal''),
    (7, CAST(1 AS bit), N''11'', N''La Altagracia''),
    (8, CAST(1 AS bit), N''24'', N''San Pedro de Macorís''),
    (9, CAST(1 AS bit), N''06'', N''Duarte''),
    (10, CAST(1 AS bit), N''09'', N''Espaillat''),
    (11, CAST(1 AS bit), N''12'', N''La Romana''),
    (12, CAST(1 AS bit), N''04'', N''Barahona'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Provincias]'))
        SET IDENTITY_INSERT [Provincias] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [Activo], [Codigo], [Descripcion], [Nombre])
    VALUES (1, CAST(1 AS bit), N''ANALISTA'', N''Evalúa solicitudes y captura el expediente del socio.'', N''Analista de crédito''),
    (2, CAST(1 AS bit), N''SUPERVISOR'', N''Revisa y puede sobrescribir evaluaciones del analista.'', N''Supervisor''),
    (3, CAST(1 AS bit), N''OFICIAL_CREDITO'', N''Autoriza desembolsos y gestiona la relación con el socio.'', N''Oficial de crédito''),
    (4, CAST(1 AS bit), N''COMITE'', N''Decide sobre solicitudes que exceden el monto delegado.'', N''Comité de crédito''),
    (5, CAST(1 AS bit), N''ADMINISTRADOR'', N''Configura catálogos, modelo de scoring y usuarios.'', N''Administrador del sistema'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AniosMinimos', N'Codigo', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[SituacionesLaborales]'))
        SET IDENTITY_INSERT [SituacionesLaborales] ON;
    EXEC(N'INSERT INTO [SituacionesLaborales] ([Id], [Activo], [AniosMinimos], [Codigo], [Nombre], [PuntajeScoring])
    VALUES (1, CAST(1 AS bit), 2.0, N''ESTABLE'', N''Estable: 2 o más años en la misma empresa'', 10.0),
    (2, CAST(1 AS bit), 0.0, N''REGULAR'', N''Regular: menos de 2 años laborando'', 6.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AniosMinimos', N'Codigo', N'Nombre', N'PuntajeScoring') AND [object_id] = OBJECT_ID(N'[SituacionesLaborales]'))
        SET IDENTITY_INSERT [SituacionesLaborales] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AniosMinimos', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[SituacionesLaborales]'))
        SET IDENTITY_INSERT [SituacionesLaborales] ON;
    EXEC(N'INSERT INTO [SituacionesLaborales] ([Id], [Activo], [AniosMinimos], [Codigo], [Nombre])
    VALUES (3, CAST(1 AS bit), NULL, N''DEFICIENTE'', N''Deficiente: ingresos esporádicos, no está laborando'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AniosMinimos', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[SituacionesLaborales]'))
        SET IDENTITY_INSERT [SituacionesLaborales] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] ON;
    EXEC(N'INSERT INTO [TiposDocumento] ([Id], [Activo], [AplicaACliente], [Codigo], [Nombre], [ObligatorioPorDefecto])
    VALUES (1, CAST(1 AS bit), CAST(1 AS bit), N''CEDULA'', N''Cédula de identidad y electoral'', CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] ON;
    EXEC(N'INSERT INTO [TiposDocumento] ([Id], [Activo], [AplicaACliente], [Codigo], [Nombre])
    VALUES (2, CAST(1 AS bit), CAST(1 AS bit), N''ACTA_MATRIMONIO'', N''Acta de matrimonio'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] ON;
    EXEC(N'INSERT INTO [TiposDocumento] ([Id], [Activo], [AplicaACliente], [Codigo], [Nombre], [ObligatorioPorDefecto])
    VALUES (3, CAST(1 AS bit), CAST(1 AS bit), N''CARTA_TRABAJO'', N''Carta de trabajo'', CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaASolicitud', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] ON;
    EXEC(N'INSERT INTO [TiposDocumento] ([Id], [Activo], [AplicaASolicitud], [Codigo], [Nombre])
    VALUES (4, CAST(1 AS bit), CAST(1 AS bit), N''ESTADOS_FINANCIEROS'', N''Estados financieros'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaASolicitud', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] ON;
    EXEC(N'INSERT INTO [TiposDocumento] ([Id], [Activo], [AplicaACliente], [Codigo], [Nombre], [ObligatorioPorDefecto])
    VALUES (5, CAST(1 AS bit), CAST(1 AS bit), N''REFERENCIAS'', N''Referencias personales y comerciales'', CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaASolicitud', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] ON;
    EXEC(N'INSERT INTO [TiposDocumento] ([Id], [Activo], [AplicaASolicitud], [Codigo], [Nombre])
    VALUES (6, CAST(1 AS bit), CAST(1 AS bit), N''TASACION'', N''Tasación de garantía''),
    (7, CAST(1 AS bit), CAST(1 AS bit), N''ACTO_GARANTIA'', N''Acto de constitución de garantía'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaASolicitud', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] ON;
    EXEC(N'INSERT INTO [TiposDocumento] ([Id], [Activo], [AplicaACliente], [Codigo], [Nombre], [ObligatorioPorDefecto])
    VALUES (8, CAST(1 AS bit), CAST(1 AS bit), N''ESTADO_CUENTA'', N''Estado de cuenta bancario'', CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AplicaACliente', N'Codigo', N'Nombre', N'ObligatorioPorDefecto') AND [object_id] = OBJECT_ID(N'[TiposDocumento]'))
        SET IDENTITY_INSERT [TiposDocumento] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'RequiereTasacion', N'VigenciaTasacionMeses') AND [object_id] = OBJECT_ID(N'[TiposGarantia]'))
        SET IDENTITY_INSERT [TiposGarantia] ON;
    EXEC(N'INSERT INTO [TiposGarantia] ([Id], [Activo], [Codigo], [Nombre], [RequiereTasacion], [VigenciaTasacionMeses])
    VALUES (1, CAST(1 AS bit), N''HIPOTECARIA'', N''Hipotecaria'', CAST(1 AS bit), 12),
    (2, CAST(1 AS bit), N''PRENDARIA'', N''Prendaria'', CAST(1 AS bit), 12)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'RequiereTasacion', N'VigenciaTasacionMeses') AND [object_id] = OBJECT_ID(N'[TiposGarantia]'))
        SET IDENTITY_INSERT [TiposGarantia] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'VigenciaTasacionMeses') AND [object_id] = OBJECT_ID(N'[TiposGarantia]'))
        SET IDENTITY_INSERT [TiposGarantia] ON;
    EXEC(N'INSERT INTO [TiposGarantia] ([Id], [Activo], [Codigo], [Nombre], [VigenciaTasacionMeses])
    VALUES (3, CAST(1 AS bit), N''FIDUCIARIA'', N''Fiduciaria'', NULL),
    (4, CAST(1 AS bit), N''OTRA'', N''Otra'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'VigenciaTasacionMeses') AND [object_id] = OBJECT_ID(N'[TiposGarantia]'))
        SET IDENTITY_INSERT [TiposGarantia] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MontoMaximo', N'MontoMinimo', N'Nombre', N'PlazoMaximoMeses', N'PlazoMinimoMeses', N'PuntajeScoring', N'TasaAnualDefecto') AND [object_id] = OBJECT_ID(N'[TiposProducto]'))
        SET IDENTITY_INSERT [TiposProducto] ON;
    EXEC(N'INSERT INTO [TiposProducto] ([Id], [Activo], [Codigo], [MontoMaximo], [MontoMinimo], [Nombre], [PlazoMaximoMeses], [PlazoMinimoMeses], [PuntajeScoring], [TasaAnualDefecto])
    VALUES (1, CAST(1 AS bit), N''CONSUMO'', 500000.0, 10000.0, N''Préstamo de consumo'', 48, 6, 4.0, 22.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MontoMaximo', N'MontoMinimo', N'Nombre', N'PlazoMaximoMeses', N'PlazoMinimoMeses', N'PuntajeScoring', N'TasaAnualDefecto') AND [object_id] = OBJECT_ID(N'[TiposProducto]'))
        SET IDENTITY_INSERT [TiposProducto] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ExigeGarantia', N'MontoMaximo', N'MontoMinimo', N'Nombre', N'PlazoMaximoMeses', N'PlazoMinimoMeses', N'PuntajeScoring', N'TasaAnualDefecto') AND [object_id] = OBJECT_ID(N'[TiposProducto]'))
        SET IDENTITY_INSERT [TiposProducto] ON;
    EXEC(N'INSERT INTO [TiposProducto] ([Id], [Activo], [Codigo], [ExigeGarantia], [MontoMaximo], [MontoMinimo], [Nombre], [PlazoMaximoMeses], [PlazoMinimoMeses], [PuntajeScoring], [TasaAnualDefecto])
    VALUES (2, CAST(1 AS bit), N''COMERCIAL'', CAST(1 AS bit), 3000000.0, 50000.0, N''Préstamo comercial / capital de trabajo'', 60, 6, 4.0, 18.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ExigeGarantia', N'MontoMaximo', N'MontoMinimo', N'Nombre', N'PlazoMaximoMeses', N'PlazoMinimoMeses', N'PuntajeScoring', N'TasaAnualDefecto') AND [object_id] = OBJECT_ID(N'[TiposProducto]'))
        SET IDENTITY_INSERT [TiposProducto] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AdmiteInicial', N'Codigo', N'ExigeGarantia', N'MontoMaximo', N'MontoMinimo', N'Nombre', N'PlazoMaximoMeses', N'PlazoMinimoMeses', N'PuntajeScoring', N'TasaAnualDefecto') AND [object_id] = OBJECT_ID(N'[TiposProducto]'))
        SET IDENTITY_INSERT [TiposProducto] ON;
    EXEC(N'INSERT INTO [TiposProducto] ([Id], [Activo], [AdmiteInicial], [Codigo], [ExigeGarantia], [MontoMaximo], [MontoMinimo], [Nombre], [PlazoMaximoMeses], [PlazoMinimoMeses], [PuntajeScoring], [TasaAnualDefecto])
    VALUES (3, CAST(1 AS bit), CAST(1 AS bit), N''HIPOTECARIO'', CAST(1 AS bit), 15000000.0, 500000.0, N''Préstamo hipotecario'', 240, 60, 4.0, 12.5),
    (4, CAST(1 AS bit), CAST(1 AS bit), N''VEHICULAR'', CAST(1 AS bit), 4000000.0, 200000.0, N''Préstamo vehicular'', 72, 12, 4.0, 15.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'AdmiteInicial', N'Codigo', N'ExigeGarantia', N'MontoMaximo', N'MontoMinimo', N'Nombre', N'PlazoMaximoMeses', N'PlazoMinimoMeses', N'PuntajeScoring', N'TasaAnualDefecto') AND [object_id] = OBJECT_ID(N'[TiposProducto]'))
        SET IDENTITY_INSERT [TiposProducto] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ComputaIngresoPorDefecto', N'EsUnicoPorSolicitud', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] ON;
    EXEC(N'INSERT INTO [TiposRelacionado] ([Id], [Activo], [Codigo], [ComputaIngresoPorDefecto], [EsUnicoPorSolicitud], [Nombre])
    VALUES (1, CAST(1 AS bit), N''TITULAR'', CAST(1 AS bit), CAST(1 AS bit), N''Titular'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ComputaIngresoPorDefecto', N'EsUnicoPorSolicitud', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ComputaIngresoPorDefecto', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] ON;
    EXEC(N'INSERT INTO [TiposRelacionado] ([Id], [Activo], [Codigo], [ComputaIngresoPorDefecto], [Nombre])
    VALUES (2, CAST(1 AS bit), N''CODEUDOR'', CAST(1 AS bit), N''Codeudor'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ComputaIngresoPorDefecto', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] ON;
    EXEC(N'INSERT INTO [TiposRelacionado] ([Id], [Activo], [Codigo], [Nombre])
    VALUES (3, CAST(1 AS bit), N''FIADOR'', N''Fiador''),
    (4, CAST(1 AS bit), N''AVAL'', N''Aval'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ComputaIngresoPorDefecto', N'EsUnicoPorSolicitud', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] ON;
    EXEC(N'INSERT INTO [TiposRelacionado] ([Id], [Activo], [Codigo], [ComputaIngresoPorDefecto], [EsUnicoPorSolicitud], [Nombre])
    VALUES (5, CAST(1 AS bit), N''CONYUGE'', CAST(1 AS bit), CAST(1 AS bit), N''Cónyuge'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'ComputaIngresoPorDefecto', N'EsUnicoPorSolicitud', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposRelacionado]'))
        SET IDENTITY_INSERT [TiposRelacionado] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Apellidos', N'CodigoEmpleado', N'Email', N'FechaBloqueo', N'FechaCreacion', N'FechaModificacion', N'FechaUltimoAcceso', N'HashContrasena', N'NombreUsuario', N'Nombres', N'UsuarioCreacionId', N'UsuarioModificacionId') AND [object_id] = OBJECT_ID(N'[Usuarios]'))
        SET IDENTITY_INSERT [Usuarios] ON;
    EXEC(N'INSERT INTO [Usuarios] ([Id], [Activo], [Apellidos], [CodigoEmpleado], [Email], [FechaBloqueo], [FechaCreacion], [FechaModificacion], [FechaUltimoAcceso], [HashContrasena], [NombreUsuario], [Nombres], [UsuarioCreacionId], [UsuarioModificacionId])
    VALUES (''00000000-0000-0000-0000-000000000001'', CAST(1 AS bit), N''Del Sistema'', N''EMP-0001'', N''admin@sigec.local'', NULL, ''2026-08-01T00:00:00.0000000Z'', NULL, NULL, N''$2a$11$HWQnvNdj9DO6zb4LwryjIeBCS2T8n2Fq/zF8OvQ5u66naxG6zclAK'', N''admin'', N''Administrador'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Apellidos', N'CodigoEmpleado', N'Email', N'FechaBloqueo', N'FechaCreacion', N'FechaModificacion', N'FechaUltimoAcceso', N'HashContrasena', N'NombreUsuario', N'Nombres', N'UsuarioCreacionId', N'UsuarioModificacionId') AND [object_id] = OBJECT_ID(N'[Usuarios]'))
        SET IDENTITY_INSERT [Usuarios] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EsVigente', N'Estado', N'FechaArchivado', N'FechaCreacion', N'FechaModificacion', N'FechaPublicacion', N'Nombre', N'Notas', N'NumeroVersion', N'PuntajeMaximoTotal', N'UsuarioCreacionId', N'UsuarioModificacionId') AND [object_id] = OBJECT_ID(N'[ModelosScoring]'))
        SET IDENTITY_INSERT [ModelosScoring] ON;
    EXEC(N'INSERT INTO [ModelosScoring] ([Id], [EsVigente], [Estado], [FechaArchivado], [FechaCreacion], [FechaModificacion], [FechaPublicacion], [Nombre], [Notas], [NumeroVersion], [PuntajeMaximoTotal], [UsuarioCreacionId], [UsuarioModificacionId])
    VALUES (''20000000-0000-0000-0000-000000000001'', CAST(1 AS bit), 2, NULL, ''2026-08-01T00:00:00.0000000Z'', NULL, ''2026-08-01T00:00:00.0000000Z'', N''Modelo semilla v2 — capacidad de pago'', N''Reestructuración de "evaluar la solicitud" a "evaluar la capacidad de pago": 4 grupos (A=35, B=35, C=20, D=10), NoAplica sale del denominador, tramos [inferior, superior).'', 2, 100.0, ''00000000-0000-0000-0000-000000000001'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EsVigente', N'Estado', N'FechaArchivado', N'FechaCreacion', N'FechaModificacion', N'FechaPublicacion', N'Nombre', N'Notas', N'NumeroVersion', N'PuntajeMaximoTotal', N'UsuarioCreacionId', N'UsuarioModificacionId') AND [object_id] = OBJECT_ID(N'[ModelosScoring]'))
        SET IDENTITY_INSERT [ModelosScoring] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'ProvinciaId') AND [object_id] = OBJECT_ID(N'[Municipios]'))
        SET IDENTITY_INSERT [Municipios] ON;
    EXEC(N'INSERT INTO [Municipios] ([Id], [Activo], [Codigo], [Nombre], [ProvinciaId])
    VALUES (1, CAST(1 AS bit), N''0101'', N''Santo Domingo de Guzmán'', 1),
    (2, CAST(1 AS bit), N''3201'', N''Santo Domingo Este'', 2),
    (3, CAST(1 AS bit), N''3202'', N''Santo Domingo Norte'', 2),
    (4, CAST(1 AS bit), N''3203'', N''Santo Domingo Oeste'', 2),
    (5, CAST(1 AS bit), N''3204'', N''Boca Chica'', 2),
    (6, CAST(1 AS bit), N''3205'', N''Los Alcarrizos'', 2),
    (7, CAST(1 AS bit), N''2501'', N''Santiago de los Caballeros'', 3),
    (8, CAST(1 AS bit), N''2502'', N''Tamboril'', 3),
    (9, CAST(1 AS bit), N''2503'', N''Villa González'', 3),
    (10, CAST(1 AS bit), N''1301'', N''La Vega'', 4),
    (11, CAST(1 AS bit), N''1302'', N''Jarabacoa'', 4),
    (12, CAST(1 AS bit), N''1303'', N''Constanza'', 4),
    (13, CAST(1 AS bit), N''1801'', N''Puerto Plata'', 5),
    (14, CAST(1 AS bit), N''1802'', N''Sosúa'', 5),
    (15, CAST(1 AS bit), N''2201'', N''San Cristóbal'', 6),
    (16, CAST(1 AS bit), N''2202'', N''Bajos de Haina'', 6),
    (17, CAST(1 AS bit), N''1101'', N''Salvaleón de Higüey'', 7),
    (18, CAST(1 AS bit), N''1102'', N''Verón-Punta Cana'', 7),
    (19, CAST(1 AS bit), N''2401'', N''San Pedro de Macorís'', 8),
    (20, CAST(1 AS bit), N''0601'', N''San Francisco de Macorís'', 9),
    (21, CAST(1 AS bit), N''0901'', N''Moca'', 10),
    (22, CAST(1 AS bit), N''1201'', N''La Romana'', 11),
    (23, CAST(1 AS bit), N''0401'', N''Barahona'', 12)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'ProvinciaId') AND [object_id] = OBJECT_ID(N'[Municipios]'))
        SET IDENTITY_INSERT [Municipios] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EsVigente', N'FactorDestinoMaximo', N'FechaCreacion', N'FechaModificacion', N'FechaVigenciaDesde', N'FechaVigenciaHasta', N'MinimoBaseEvaluable', N'MontoMaximoSinComite', N'NumeroVersion', N'PorcentajeMaxComprometible', N'PorcentajeMaxEndeudamiento', N'UmbralAprobacion', N'UsuarioCreacionId', N'UsuarioModificacionId', N'VigenciaBuroDias') AND [object_id] = OBJECT_ID(N'[PoliticasCredito]'))
        SET IDENTITY_INSERT [PoliticasCredito] ON;
    EXEC(N'INSERT INTO [PoliticasCredito] ([Id], [EsVigente], [FactorDestinoMaximo], [FechaCreacion], [FechaModificacion], [FechaVigenciaDesde], [FechaVigenciaHasta], [MinimoBaseEvaluable], [MontoMaximoSinComite], [NumeroVersion], [PorcentajeMaxComprometible], [PorcentajeMaxEndeudamiento], [UmbralAprobacion], [UsuarioCreacionId], [UsuarioModificacionId], [VigenciaBuroDias])
    VALUES (''25000000-0000-0000-0000-000000000001'', CAST(1 AS bit), 1.05, ''2026-08-01T00:00:00.0000000Z'', NULL, ''2026-08-01T00:00:00.0000000Z'', NULL, 70.0, 1000000.0, 1, 40.0, 33.0, 60.0, ''00000000-0000-0000-0000-000000000001'', NULL, 30)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EsVigente', N'FactorDestinoMaximo', N'FechaCreacion', N'FechaModificacion', N'FechaVigenciaDesde', N'FechaVigenciaHasta', N'MinimoBaseEvaluable', N'MontoMaximoSinComite', N'NumeroVersion', N'PorcentajeMaxComprometible', N'PorcentajeMaxEndeudamiento', N'UmbralAprobacion', N'UsuarioCreacionId', N'UsuarioModificacionId', N'VigenciaBuroDias') AND [object_id] = OBJECT_ID(N'[PoliticasCredito]'))
        SET IDENTITY_INSERT [PoliticasCredito] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] ON;
    EXEC(N'INSERT INTO [RolesPermisos] ([PermisoId], [RolId], [FechaAsignacion])
    VALUES (1, 1, ''2026-08-01T00:00:00.0000000Z''),
    (2, 1, ''2026-08-01T00:00:00.0000000Z''),
    (6, 1, ''2026-08-01T00:00:00.0000000Z''),
    (1, 2, ''2026-08-01T00:00:00.0000000Z''),
    (3, 2, ''2026-08-01T00:00:00.0000000Z''),
    (5, 2, ''2026-08-01T00:00:00.0000000Z''),
    (6, 2, ''2026-08-01T00:00:00.0000000Z''),
    (1, 3, ''2026-08-01T00:00:00.0000000Z''),
    (2, 3, ''2026-08-01T00:00:00.0000000Z''),
    (6, 3, ''2026-08-01T00:00:00.0000000Z''),
    (7, 3, ''2026-08-01T00:00:00.0000000Z''),
    (1, 4, ''2026-08-01T00:00:00.0000000Z''),
    (4, 4, ''2026-08-01T00:00:00.0000000Z''),
    (1, 5, ''2026-08-01T00:00:00.0000000Z''),
    (2, 5, ''2026-08-01T00:00:00.0000000Z''),
    (3, 5, ''2026-08-01T00:00:00.0000000Z''),
    (4, 5, ''2026-08-01T00:00:00.0000000Z''),
    (5, 5, ''2026-08-01T00:00:00.0000000Z''),
    (6, 5, ''2026-08-01T00:00:00.0000000Z''),
    (7, 5, ''2026-08-01T00:00:00.0000000Z''),
    (8, 5, ''2026-08-01T00:00:00.0000000Z''),
    (9, 5, ''2026-08-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RolId', N'UsuarioId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[UsuariosRoles]'))
        SET IDENTITY_INSERT [UsuariosRoles] ON;
    EXEC(N'INSERT INTO [UsuariosRoles] ([RolId], [UsuarioId], [FechaAsignacion])
    VALUES (5, ''00000000-0000-0000-0000-000000000001'', ''2026-08-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RolId', N'UsuarioId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[UsuariosRoles]'))
        SET IDENTITY_INSERT [UsuariosRoles] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'Decision', N'ModeloScoringId', N'Nombre', N'PorcentajeDesde', N'PorcentajeHasta') AND [object_id] = OBJECT_ID(N'[BandasRiesgo]'))
        SET IDENTITY_INSERT [BandasRiesgo] ON;
    EXEC(N'INSERT INTO [BandasRiesgo] ([Id], [Color], [Decision], [ModeloScoringId], [Nombre], [PorcentajeDesde], [PorcentajeHasta])
    VALUES (''24000000-0000-0000-0000-000000000001'', N''#DC2626'', 3, ''20000000-0000-0000-0000-000000000001'', N''Alto riesgo'', 0.0, 60.0),
    (''24000000-0000-0000-0000-000000000002'', N''#F59E0B'', 2, ''20000000-0000-0000-0000-000000000001'', N''Riesgo moderado'', 60.0, 80.0),
    (''24000000-0000-0000-0000-000000000003'', N''#16A34A'', 1, ''20000000-0000-0000-0000-000000000001'', N''Bajo riesgo'', 80.0, 100.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'Decision', N'ModeloScoringId', N'Nombre', N'PorcentajeDesde', N'PorcentajeHasta') AND [object_id] = OBJECT_ID(N'[BandasRiesgo]'))
        SET IDENTITY_INSERT [BandasRiesgo] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descripcion', N'Letra', N'ModeloScoringId', N'Orden', N'PuntajeMaximo') AND [object_id] = OBJECT_ID(N'[GruposIndicador]'))
        SET IDENTITY_INSERT [GruposIndicador] ON;
    EXEC(N'INSERT INTO [GruposIndicador] ([Id], [Descripcion], [Letra], [ModeloScoringId], [Orden], [PuntajeMaximo])
    VALUES (''21000000-0000-0000-0000-00000000000a'', N''Capacidad de Pago — ¿le da el bolsillo?'', ''A'', ''20000000-0000-0000-0000-000000000001'', 1, 35.0),
    (''21000000-0000-0000-0000-00000000000b'', N''Voluntad de Pago — ¿paga cuando puede?'', ''B'', ''20000000-0000-0000-0000-000000000001'', 2, 35.0),
    (''21000000-0000-0000-0000-00000000000c'', N''Sostenibilidad de Ingresos — ¿el ingreso se mantiene?'', ''C'', ''20000000-0000-0000-0000-000000000001'', 3, 20.0),
    (''21000000-0000-0000-0000-00000000000d'', N''Otros Criterios — juicio del analista y contexto'', ''D'', ''20000000-0000-0000-0000-000000000001'', 4, 10.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descripcion', N'Letra', N'ModeloScoringId', N'Orden', N'PuntajeMaximo') AND [object_id] = OBJECT_ID(N'[GruposIndicador]'))
        SET IDENTITY_INSERT [GruposIndicador] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MunicipioId', N'Nombre') AND [object_id] = OBJECT_ID(N'[Sectores]'))
        SET IDENTITY_INSERT [Sectores] ON;
    EXEC(N'INSERT INTO [Sectores] ([Id], [Activo], [Codigo], [MunicipioId], [Nombre])
    VALUES (1, CAST(1 AS bit), N''010101'', 1, N''Piantini''),
    (2, CAST(1 AS bit), N''010102'', 1, N''Naco''),
    (3, CAST(1 AS bit), N''010103'', 1, N''Gazcue''),
    (4, CAST(1 AS bit), N''010104'', 1, N''Los Ríos''),
    (5, CAST(1 AS bit), N''010105'', 1, N''Villa Consuelo''),
    (6, CAST(1 AS bit), N''320101'', 2, N''Los Mina''),
    (7, CAST(1 AS bit), N''320102'', 2, N''Alma Rosa''),
    (8, CAST(1 AS bit), N''320103'', 2, N''San Isidro''),
    (9, CAST(1 AS bit), N''250101'', 7, N''Los Jardines''),
    (10, CAST(1 AS bit), N''250102'', 7, N''Gurabo''),
    (11, CAST(1 AS bit), N''250103'', 7, N''La Otra Banda''),
    (12, CAST(1 AS bit), N''130101'', 10, N''Centro Ciudad''),
    (13, CAST(1 AS bit), N''130102'', 10, N''Pontón'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MunicipioId', N'Nombre') AND [object_id] = OBJECT_ID(N'[Sectores]'))
        SET IDENTITY_INSERT [Sectores] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Codigo', N'Descripcion', N'GrupoIndicadorId', N'ModeloScoringId', N'Nombre', N'Orden', N'OrigenDatoId', N'PuntajeMaximo', N'ReglaAplicabilidad', N'TipoDato', N'TipoResolucion', N'UnidadNatural') AND [object_id] = OBJECT_ID(N'[VariablesScoring]'))
        SET IDENTITY_INSERT [VariablesScoring] ON;
    EXEC(N'INSERT INTO [VariablesScoring] ([Id], [Activa], [Codigo], [Descripcion], [GrupoIndicadorId], [ModeloScoringId], [Nombre], [Orden], [OrigenDatoId], [PuntajeMaximo], [ReglaAplicabilidad], [TipoDato], [TipoResolucion], [UnidadNatural])
    VALUES (''22000000-0000-0000-0000-000000000001'', CAST(1 AS bit), N''CUOTA_INGRESOS'', N''Cuota mensual del préstamo solicitado sobre el ingreso bruto del grupo. Menor es mejor.'', ''21000000-0000-0000-0000-00000000000a'', ''20000000-0000-0000-0000-000000000001'', N''Cuota / Ingresos (endeudamiento)'', 1, 4, 20.0, 1, 1, 1, N''% de ingreso''),
    (''22000000-0000-0000-0000-000000000002'', CAST(1 AS bit), N''EXCEDENTE_INGRESOS_GASTOS'', N''Proporción del ingreso que queda libre tras los gastos declarados en el expediente.'', ''21000000-0000-0000-0000-00000000000a'', ''20000000-0000-0000-0000-000000000001'', N''Excedente ingresos vs gastos'', 2, 1, 10.0, 1, 1, 1, N''% de excedente''),
    (''22000000-0000-0000-0000-000000000003'', CAST(1 AS bit), N''VALOR_INICIAL'', N''Inicial aportada por el socio sobre el monto solicitado. No aplica en productos sin inicial.'', ''21000000-0000-0000-0000-00000000000a'', ''20000000-0000-0000-0000-000000000001'', N''Valor de inicial'', 3, 4, 5.0, 3, 1, 1, N''% del monto''),
    (''22000000-0000-0000-0000-000000000004'', CAST(1 AS bit), N''SCORE_CREDITO'', N''Score DataCrédito de la persona evaluada.'', ''21000000-0000-0000-0000-00000000000b'', ''20000000-0000-0000-0000-000000000001'', N''Score de Crédito'', 1, 3, 12.0, 1, 1, 1, N''puntos (150–950)''),
    (''22000000-0000-0000-0000-000000000005'', CAST(1 AS bit), N''PEOR_CASTIGO_LEGAL'', N''Máximo del vector de comportamiento en cualquier cuenta del buró.'', ''21000000-0000-0000-0000-00000000000b'', ''20000000-0000-0000-0000-000000000001'', N''Peor castigo legal'', 2, 3, 8.0, 1, 2, 1, N''código 0–7''),
    (''22000000-0000-0000-0000-000000000006'', CAST(1 AS bit), N''CUOTAS_ATRASADAS_ACTUALES'', N''Cuotas en mora vigentes en préstamos internos.'', ''21000000-0000-0000-0000-00000000000b'', ''20000000-0000-0000-0000-000000000001'', N''Cuotas atrasadas actualmente'', 3, 2, 8.0, 4, 1, 1, N''cuotas''),
    (''22000000-0000-0000-0000-000000000007'', CAST(1 AS bit), N''ATRASOS_HISTORIAL_EXTERNO_6M'', N''Cuotas atrasadas históricas reportadas por el buró en los últimos 6 meses.'', ''21000000-0000-0000-0000-00000000000b'', ''20000000-0000-0000-0000-000000000001'', N''Atrasos en historial externo (6 meses)'', 4, 3, 4.0, 5, 1, 1, N''atrasos''),
    (''22000000-0000-0000-0000-000000000008'', CAST(1 AS bit), N''ATRASOS_HISTORIAL_INTERNO_6M'', N''Cuotas atrasadas históricas en préstamos internos, últimos 6 meses.'', ''21000000-0000-0000-0000-00000000000b'', ''20000000-0000-0000-0000-000000000001'', N''Atrasos en historial interno (6 meses)'', 5, 2, 3.0, 4, 1, 1, N''atrasos''),
    (''22000000-0000-0000-0000-000000000009'', CAST(1 AS bit), N''SITUACION_LABORAL'', N''Estabilidad laboral declarada en el expediente.'', ''21000000-0000-0000-0000-00000000000c'', ''20000000-0000-0000-0000-000000000001'', N''Situación laboral'', 1, 1, 10.0, 1, 2, 1, N''categoría''),
    (''22000000-0000-0000-0000-00000000000a'', CAST(1 AS bit), N''MESES_EXPERIENCIA_CREDITICIA'', N''Antigüedad del préstamo o tarjeta más antiguo reportado por el buró.'', ''21000000-0000-0000-0000-00000000000c'', ''20000000-0000-0000-0000-000000000001'', N''Meses de experiencia crediticia'', 2, 3, 5.0, 1, 1, 1, N''meses''),
    (''22000000-0000-0000-0000-00000000000b'', CAST(1 AS bit), N''AHORROS'', N''Ahorro disponible del socio, expresado en cuotas equivalentes del préstamo solicitado.'', ''21000000-0000-0000-0000-00000000000c'', ''20000000-0000-0000-0000-000000000001'', N''Ahorros (en cuotas del préstamo)'', 3, 1, 5.0, 1, 1, 1, N''cuotas''),
    (''22000000-0000-0000-0000-00000000000c'', CAST(1 AS bit), N''SCORING_GARANTIA'', N''Grupo de garantía asignado a la solicitud. No aplica si el producto no exige garantía.'', ''21000000-0000-0000-0000-00000000000d'', ''20000000-0000-0000-0000-000000000001'', N''Scoring de garantía'', 1, 5, 3.0, 2, 2, 1, N''grupo de garantía''),
    (''22000000-0000-0000-0000-00000000000d'', CAST(1 AS bit), N''FINALIDAD'', N''Destino del préstamo elegido por el socio.'', ''21000000-0000-0000-0000-00000000000d'', ''20000000-0000-0000-0000-000000000001'', N''Finalidad del préstamo'', 2, 4, 4.0, 1, 2, 1, N''destino''),
    (''22000000-0000-0000-0000-00000000000e'', CAST(1 AS bit), N''CRITERIO_ANALISTA'', N''La única variable enteramente manual del modelo. Exige justificación escrita cuando se elige CON RESERVAS.'', ''21000000-0000-0000-0000-00000000000d'', ''20000000-0000-0000-0000-000000000001'', N''Criterio del analista'', 3, 4, 3.0, 1, 2, 2, N''categoría'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Codigo', N'Descripcion', N'GrupoIndicadorId', N'ModeloScoringId', N'Nombre', N'Orden', N'OrigenDatoId', N'PuntajeMaximo', N'ReglaAplicabilidad', N'TipoDato', N'TipoResolucion', N'UnidadNatural') AND [object_id] = OBJECT_ID(N'[VariablesScoring]'))
        SET IDENTITY_INSERT [VariablesScoring] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Etiqueta', N'LimiteInferior', N'LimiteSuperior', N'Orden', N'Puntaje', N'Tipo', N'ValorCategorico', N'VariableScoringId') AND [object_id] = OBJECT_ID(N'[TramosScoring]'))
        SET IDENTITY_INSERT [TramosScoring] ON;
    EXEC(N'INSERT INTO [TramosScoring] ([Id], [Etiqueta], [LimiteInferior], [LimiteSuperior], [Orden], [Puntaje], [Tipo], [ValorCategorico], [VariableScoringId])
    VALUES (''23000000-0000-0000-0000-000000000001'', N''Buena'', 0.0, 33.0, 1, 20.0, 1, NULL, ''22000000-0000-0000-0000-000000000001''),
    (''23000000-0000-0000-0000-000000000002'', N''Regular'', 33.0, 40.0, 2, 14.0, 1, NULL, ''22000000-0000-0000-0000-000000000001''),
    (''23000000-0000-0000-0000-000000000003'', N''Bajo'', 40.0, 50.0, 3, 6.0, 1, NULL, ''22000000-0000-0000-0000-000000000001''),
    (''23000000-0000-0000-0000-000000000004'', N''Deficiente'', 50.0, NULL, 4, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000001''),
    (''23000000-0000-0000-0000-000000000005'', N''Deficiente'', -1000.0, 5.0, 1, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000002''),
    (''23000000-0000-0000-0000-000000000006'', N''Regular'', 5.0, 15.0, 2, 4.0, 1, NULL, ''22000000-0000-0000-0000-000000000002''),
    (''23000000-0000-0000-0000-000000000007'', N''Bueno'', 15.0, 30.0, 3, 7.0, 1, NULL, ''22000000-0000-0000-0000-000000000002''),
    (''23000000-0000-0000-0000-000000000008'', N''Excelente'', 30.0, NULL, 4, 10.0, 1, NULL, ''22000000-0000-0000-0000-000000000002''),
    (''23000000-0000-0000-0000-000000000009'', N''Sin inicial'', 0.0, 1.0, 1, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000003''),
    (''23000000-0000-0000-0000-00000000000a'', N''Bajo'', 1.0, 10.0, 2, 1.0, 1, NULL, ''22000000-0000-0000-0000-000000000003''),
    (''23000000-0000-0000-0000-00000000000b'', N''Bueno'', 10.0, 20.0, 3, 3.0, 1, NULL, ''22000000-0000-0000-0000-000000000003''),
    (''23000000-0000-0000-0000-00000000000c'', N''Excelente'', 20.0, NULL, 4, 5.0, 1, NULL, ''22000000-0000-0000-0000-000000000003''),
    (''23000000-0000-0000-0000-00000000000d'', N''Riesgo muy alto'', 150.0, 450.0, 1, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000004''),
    (''23000000-0000-0000-0000-00000000000e'', N''Riesgo alto'', 450.0, 600.0, 2, 3.0, 1, NULL, ''22000000-0000-0000-0000-000000000004''),
    (''23000000-0000-0000-0000-00000000000f'', N''Riesgo medio'', 600.0, 700.0, 3, 6.0, 1, NULL, ''22000000-0000-0000-0000-000000000004''),
    (''23000000-0000-0000-0000-000000000010'', N''Riesgo bajo'', 700.0, 800.0, 4, 9.0, 1, NULL, ''22000000-0000-0000-0000-000000000004''),
    (''23000000-0000-0000-0000-000000000011'', N''Riesgo muy bajo'', 800.0, NULL, 5, 12.0, 1, NULL, ''22000000-0000-0000-0000-000000000004''),
    (''23000000-0000-0000-0000-000000000012'', N''Al día'', NULL, NULL, 1, 8.0, 2, N''0'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-000000000013'', N''30 días'', NULL, NULL, 2, 6.0, 2, N''1'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-000000000014'', N''60 días'', NULL, NULL, 3, 4.0, 2, N''2'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-000000000015'', N''90 días'', NULL, NULL, 4, 2.0, 2, N''3'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-000000000016'', N''120 días o más'', NULL, NULL, 5, 0.0, 2, N''4'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-000000000017'', N''120 días o más'', NULL, NULL, 6, 0.0, 2, N''5'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-000000000018'', N''120 días o más'', NULL, NULL, 7, 0.0, 2, N''6'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-000000000019'', N''Castigada'', NULL, NULL, 8, 0.0, 2, N''7'', ''22000000-0000-0000-0000-000000000005''),
    (''23000000-0000-0000-0000-00000000001a'', N''Ninguna'', 0.0, 1.0, 1, 8.0, 1, NULL, ''22000000-0000-0000-0000-000000000006''),
    (''23000000-0000-0000-0000-00000000001b'', N''Una'', 1.0, 2.0, 2, 5.0, 1, NULL, ''22000000-0000-0000-0000-000000000006''),
    (''23000000-0000-0000-0000-00000000001c'', N''Dos'', 2.0, 3.0, 3, 2.0, 1, NULL, ''22000000-0000-0000-0000-000000000006''),
    (''23000000-0000-0000-0000-00000000001d'', N''Tres o más'', 3.0, NULL, 4, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000006''),
    (''23000000-0000-0000-0000-00000000001e'', N''Ninguno'', 0.0, 1.0, 1, 4.0, 1, NULL, ''22000000-0000-0000-0000-000000000007''),
    (''23000000-0000-0000-0000-00000000001f'', N''Uno'', 1.0, 2.0, 2, 2.0, 1, NULL, ''22000000-0000-0000-0000-000000000007''),
    (''23000000-0000-0000-0000-000000000020'', N''Dos o más'', 2.0, NULL, 3, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000007''),
    (''23000000-0000-0000-0000-000000000021'', N''Ninguno'', 0.0, 1.0, 1, 3.0, 1, NULL, ''22000000-0000-0000-0000-000000000008''),
    (''23000000-0000-0000-0000-000000000022'', N''Uno'', 1.0, 2.0, 2, 1.0, 1, NULL, ''22000000-0000-0000-0000-000000000008''),
    (''23000000-0000-0000-0000-000000000023'', N''Dos o más'', 2.0, NULL, 3, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000008''),
    (''23000000-0000-0000-0000-000000000024'', N''Estable: 2 o más años en la misma empresa'', NULL, NULL, 1, 10.0, 2, N''ESTABLE'', ''22000000-0000-0000-0000-000000000009''),
    (''23000000-0000-0000-0000-000000000025'', N''Regular: menos de 2 años laborando'', NULL, NULL, 2, 6.0, 2, N''REGULAR'', ''22000000-0000-0000-0000-000000000009''),
    (''23000000-0000-0000-0000-000000000026'', N''Deficiente: ingresos esporádicos, no está laborando'', NULL, NULL, 3, 0.0, 2, N''DEFICIENTE'', ''22000000-0000-0000-0000-000000000009''),
    (''23000000-0000-0000-0000-000000000027'', N''Menos de 1 año'', 0.0, 12.0, 1, 0.0, 1, NULL, ''22000000-0000-0000-0000-00000000000a''),
    (''23000000-0000-0000-0000-000000000028'', N''1 a 2 años'', 12.0, 24.0, 2, 1.0, 1, NULL, ''22000000-0000-0000-0000-00000000000a''),
    (''23000000-0000-0000-0000-000000000029'', N''2 a 4 años'', 24.0, 48.0, 3, 3.0, 1, NULL, ''22000000-0000-0000-0000-00000000000a''),
    (''23000000-0000-0000-0000-00000000002a'', N''4 años o más'', 48.0, NULL, 4, 5.0, 1, NULL, ''22000000-0000-0000-0000-00000000000a'');
    INSERT INTO [TramosScoring] ([Id], [Etiqueta], [LimiteInferior], [LimiteSuperior], [Orden], [Puntaje], [Tipo], [ValorCategorico], [VariableScoringId])
    VALUES (''23000000-0000-0000-0000-00000000002b'', N''Sin ahorro'', 0.0, 1.0, 1, 0.0, 1, NULL, ''22000000-0000-0000-0000-00000000000b''),
    (''23000000-0000-0000-0000-00000000002c'', N''Una cuota'', 1.0, 2.0, 2, 1.0, 1, NULL, ''22000000-0000-0000-0000-00000000000b''),
    (''23000000-0000-0000-0000-00000000002d'', N''Dos cuotas'', 2.0, 3.0, 3, 3.0, 1, NULL, ''22000000-0000-0000-0000-00000000000b''),
    (''23000000-0000-0000-0000-00000000002e'', N''Tres cuotas o más'', 3.0, NULL, 4, 5.0, 1, NULL, ''22000000-0000-0000-0000-00000000000b''),
    (''23000000-0000-0000-0000-00000000002f'', N''Bienes raíces'', NULL, NULL, 1, 3.0, 2, N''BIENES_RAICES'', ''22000000-0000-0000-0000-00000000000c''),
    (''23000000-0000-0000-0000-000000000030'', N''Depósito pignorado'', NULL, NULL, 2, 3.0, 2, N''DEPOSITO_PIGNORADO'', ''22000000-0000-0000-0000-00000000000c''),
    (''23000000-0000-0000-0000-000000000031'', N''Vehículos'', NULL, NULL, 3, 2.0, 2, N''VEHICULOS'', ''22000000-0000-0000-0000-00000000000c''),
    (''23000000-0000-0000-0000-000000000032'', N''Otras garantías prendarias'', NULL, NULL, 4, 1.0, 2, N''OTRAS'', ''22000000-0000-0000-0000-00000000000c''),
    (''23000000-0000-0000-0000-000000000033'', N''Consolidación de deudas'', NULL, NULL, 1, 4.0, 2, N''CONSOLIDACION'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-000000000034'', N''Adquisición de solar / terreno'', NULL, NULL, 2, 4.0, 2, N''SOLAR'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-000000000035'', N''Adquisición de vivienda'', NULL, NULL, 3, 4.0, 2, N''VIVIENDA'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-000000000036'', N''Remodelación / mejora'', NULL, NULL, 4, 3.0, 2, N''REMODELACION'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-000000000037'', N''Negocio / capital de trabajo'', NULL, NULL, 5, 3.0, 2, N''NEGOCIO'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-000000000038'', N''Educación'', NULL, NULL, 6, 3.0, 2, N''EDUCACION'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-000000000039'', N''Salud / emergencia'', NULL, NULL, 7, 3.0, 2, N''SALUD'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-00000000003a'', N''Vehículo'', NULL, NULL, 8, 2.0, 2, N''VEHICULO'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-00000000003b'', N''Consumo / gastos personales'', NULL, NULL, 9, 1.0, 2, N''CONSUMO'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-00000000003c'', N''Viaje / vacaciones'', NULL, NULL, 10, 0.0, 2, N''VIAJE'', ''22000000-0000-0000-0000-00000000000d''),
    (''23000000-0000-0000-0000-00000000003d'', N''Favorable: referencias verificadas, sin observaciones'', NULL, NULL, 1, 3.0, 2, N''FAVORABLE'', ''22000000-0000-0000-0000-00000000000e''),
    (''23000000-0000-0000-0000-00000000003e'', N''Neutro: sin elementos a favor ni en contra'', NULL, NULL, 2, 2.0, 2, N''NEUTRO'', ''22000000-0000-0000-0000-00000000000e''),
    (''23000000-0000-0000-0000-00000000003f'', N''Con reservas: hay una observación que el analista quiere dejar constando'', NULL, NULL, 3, 0.0, 2, N''CON_RESERVAS'', ''22000000-0000-0000-0000-00000000000e'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Etiqueta', N'LimiteInferior', N'LimiteSuperior', N'Orden', N'Puntaje', N'Tipo', N'ValorCategorico', N'VariableScoringId') AND [object_id] = OBJECT_ID(N'[TramosScoring]'))
        SET IDENTITY_INSERT [TramosScoring] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810042320_Fase2_SeedsYAuth'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260810042320_Fase2_SeedsYAuth', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811040252_Fase7_PermiteSobrescritura'
)
BEGIN
    EXEC(N'UPDATE [VariablesScoring] SET [PermiteSobrescritura] = CAST(1 AS bit)
    WHERE [Id] = ''22000000-0000-0000-0000-000000000004'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811040252_Fase7_PermiteSobrescritura'
)
BEGIN
    EXEC(N'UPDATE [VariablesScoring] SET [PermiteSobrescritura] = CAST(1 AS bit)
    WHERE [Id] = ''22000000-0000-0000-0000-000000000005'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811040252_Fase7_PermiteSobrescritura'
)
BEGIN
    EXEC(N'UPDATE [VariablesScoring] SET [PermiteSobrescritura] = CAST(1 AS bit)
    WHERE [Id] = ''22000000-0000-0000-0000-000000000009'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811040252_Fase7_PermiteSobrescritura'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260811040252_Fase7_PermiteSobrescritura', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811173921_Fase12_CatalogoGeograficoCompleto'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Provincias]'))
        SET IDENTITY_INSERT [Provincias] ON;
    EXEC(N'INSERT INTO [Provincias] ([Id], [Activo], [Codigo], [Nombre])
    VALUES (13, CAST(1 AS bit), N''02'', N''Azua''),
    (14, CAST(1 AS bit), N''03'', N''Bahoruco''),
    (15, CAST(1 AS bit), N''05'', N''Dajabón''),
    (16, CAST(1 AS bit), N''07'', N''Elías Piña''),
    (17, CAST(1 AS bit), N''08'', N''El Seibo''),
    (18, CAST(1 AS bit), N''19'', N''Hato Mayor''),
    (19, CAST(1 AS bit), N''30'', N''Hermanas Mirabal''),
    (20, CAST(1 AS bit), N''10'', N''Independencia''),
    (21, CAST(1 AS bit), N''14'', N''María Trinidad Sánchez''),
    (22, CAST(1 AS bit), N''28'', N''Monseñor Nouel''),
    (23, CAST(1 AS bit), N''15'', N''Monte Cristi''),
    (24, CAST(1 AS bit), N''29'', N''Monte Plata''),
    (25, CAST(1 AS bit), N''16'', N''Pedernales''),
    (26, CAST(1 AS bit), N''17'', N''Peravia''),
    (27, CAST(1 AS bit), N''20'', N''Samaná''),
    (28, CAST(1 AS bit), N''23'', N''Sánchez Ramírez''),
    (29, CAST(1 AS bit), N''31'', N''San José de Ocoa''),
    (30, CAST(1 AS bit), N''21'', N''San Juan''),
    (31, CAST(1 AS bit), N''26'', N''Santiago Rodríguez''),
    (32, CAST(1 AS bit), N''27'', N''Valverde'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Provincias]'))
        SET IDENTITY_INSERT [Provincias] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811173921_Fase12_CatalogoGeograficoCompleto'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MunicipioId', N'Nombre') AND [object_id] = OBJECT_ID(N'[Sectores]'))
        SET IDENTITY_INSERT [Sectores] ON;
    EXEC(N'INSERT INTO [Sectores] ([Id], [Activo], [Codigo], [MunicipioId], [Nombre])
    VALUES (14, CAST(1 AS bit), N''320201'', 3, N''Centro''),
    (15, CAST(1 AS bit), N''320301'', 4, N''Centro''),
    (16, CAST(1 AS bit), N''320401'', 5, N''Centro''),
    (17, CAST(1 AS bit), N''320501'', 6, N''Centro''),
    (18, CAST(1 AS bit), N''250201'', 8, N''Centro''),
    (19, CAST(1 AS bit), N''250301'', 9, N''Centro''),
    (20, CAST(1 AS bit), N''130201'', 11, N''Centro''),
    (21, CAST(1 AS bit), N''130301'', 12, N''Centro''),
    (22, CAST(1 AS bit), N''180101'', 13, N''Centro''),
    (23, CAST(1 AS bit), N''180201'', 14, N''Centro''),
    (24, CAST(1 AS bit), N''220101'', 15, N''Centro''),
    (25, CAST(1 AS bit), N''220201'', 16, N''Centro''),
    (26, CAST(1 AS bit), N''110101'', 17, N''Centro''),
    (27, CAST(1 AS bit), N''110201'', 18, N''Centro''),
    (28, CAST(1 AS bit), N''240101'', 19, N''Centro''),
    (29, CAST(1 AS bit), N''060101'', 20, N''Centro''),
    (30, CAST(1 AS bit), N''090101'', 21, N''Centro''),
    (31, CAST(1 AS bit), N''120101'', 22, N''Centro''),
    (32, CAST(1 AS bit), N''040101'', 23, N''Centro'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MunicipioId', N'Nombre') AND [object_id] = OBJECT_ID(N'[Sectores]'))
        SET IDENTITY_INSERT [Sectores] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811173921_Fase12_CatalogoGeograficoCompleto'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'ProvinciaId') AND [object_id] = OBJECT_ID(N'[Municipios]'))
        SET IDENTITY_INSERT [Municipios] ON;
    EXEC(N'INSERT INTO [Municipios] ([Id], [Activo], [Codigo], [Nombre], [ProvinciaId])
    VALUES (24, CAST(1 AS bit), N''0201'', N''Azua de Compostela'', 13),
    (25, CAST(1 AS bit), N''0301'', N''Neiba'', 14),
    (26, CAST(1 AS bit), N''0501'', N''Dajabón'', 15),
    (27, CAST(1 AS bit), N''0701'', N''Comendador'', 16),
    (28, CAST(1 AS bit), N''0801'', N''Santa Cruz de El Seibo'', 17),
    (29, CAST(1 AS bit), N''1901'', N''Hato Mayor del Rey'', 18),
    (30, CAST(1 AS bit), N''3001'', N''Salcedo'', 19),
    (31, CAST(1 AS bit), N''1001'', N''Jimaní'', 20),
    (32, CAST(1 AS bit), N''1401'', N''Nagua'', 21),
    (33, CAST(1 AS bit), N''2801'', N''Bonao'', 22),
    (34, CAST(1 AS bit), N''1501'', N''Monte Cristi'', 23),
    (35, CAST(1 AS bit), N''2901'', N''Monte Plata'', 24),
    (36, CAST(1 AS bit), N''1601'', N''Pedernales'', 25),
    (37, CAST(1 AS bit), N''1701'', N''Baní'', 26),
    (38, CAST(1 AS bit), N''2001'', N''Samaná'', 27),
    (39, CAST(1 AS bit), N''2301'', N''Cotuí'', 28),
    (40, CAST(1 AS bit), N''3101'', N''San José de Ocoa'', 29),
    (41, CAST(1 AS bit), N''2101'', N''San Juan de la Maguana'', 30),
    (42, CAST(1 AS bit), N''2601'', N''San Ignacio de Sabaneta'', 31),
    (43, CAST(1 AS bit), N''2701'', N''Mao'', 32)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'ProvinciaId') AND [object_id] = OBJECT_ID(N'[Municipios]'))
        SET IDENTITY_INSERT [Municipios] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811173921_Fase12_CatalogoGeograficoCompleto'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MunicipioId', N'Nombre') AND [object_id] = OBJECT_ID(N'[Sectores]'))
        SET IDENTITY_INSERT [Sectores] ON;
    EXEC(N'INSERT INTO [Sectores] ([Id], [Activo], [Codigo], [MunicipioId], [Nombre])
    VALUES (33, CAST(1 AS bit), N''020101'', 24, N''Centro''),
    (34, CAST(1 AS bit), N''030101'', 25, N''Centro''),
    (35, CAST(1 AS bit), N''050101'', 26, N''Centro''),
    (36, CAST(1 AS bit), N''070101'', 27, N''Centro''),
    (37, CAST(1 AS bit), N''080101'', 28, N''Centro''),
    (38, CAST(1 AS bit), N''190101'', 29, N''Centro''),
    (39, CAST(1 AS bit), N''300101'', 30, N''Centro''),
    (40, CAST(1 AS bit), N''100101'', 31, N''Centro''),
    (41, CAST(1 AS bit), N''140101'', 32, N''Centro''),
    (42, CAST(1 AS bit), N''280101'', 33, N''Centro''),
    (43, CAST(1 AS bit), N''150101'', 34, N''Centro''),
    (44, CAST(1 AS bit), N''290101'', 35, N''Centro''),
    (45, CAST(1 AS bit), N''160101'', 36, N''Centro''),
    (46, CAST(1 AS bit), N''170101'', 37, N''Centro''),
    (47, CAST(1 AS bit), N''200101'', 38, N''Centro''),
    (48, CAST(1 AS bit), N''230101'', 39, N''Centro''),
    (49, CAST(1 AS bit), N''310101'', 40, N''Centro''),
    (50, CAST(1 AS bit), N''210101'', 41, N''Centro''),
    (51, CAST(1 AS bit), N''260101'', 42, N''Centro''),
    (52, CAST(1 AS bit), N''270101'', 43, N''Centro'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'MunicipioId', N'Nombre') AND [object_id] = OBJECT_ID(N'[Sectores]'))
        SET IDENTITY_INSERT [Sectores] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811173921_Fase12_CatalogoGeograficoCompleto'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260811173921_Fase12_CatalogoGeograficoCompleto', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811174451_Fase12_TipoSituacionLaboral'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [TipoSituacionLaboral] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811174451_Fase12_TipoSituacionLaboral'
)
BEGIN
    EXEC(N'ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [CK_ActividadesEconomicas_TipoSituacionLaboral] CHECK ([TipoSituacionLaboral] BETWEEN 1 AND 5)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811174451_Fase12_TipoSituacionLaboral'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260811174451_Fase12_TipoSituacionLaboral', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811191450_Fase12_MotivoRecomendacionMasLargo'
)
BEGIN
    DECLARE @var27 nvarchar(max);
    SELECT @var27 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PropuestasCredito]') AND [c].[name] = N'MotivoRecomendacion');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [PropuestasCredito] DROP CONSTRAINT ' + @var27 + ';');
    ALTER TABLE [PropuestasCredito] ALTER COLUMN [MotivoRecomendacion] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811191450_Fase12_MotivoRecomendacionMasLargo'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260811191450_Fase12_MotivoRecomendacionMasLargo', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811213147_Fase13_ConsultasExternasBuro'
)
BEGIN
    CREATE TABLE [ConsultasExternasBuro] (
        [Id] uniqueidentifier NOT NULL,
        [NumeroCedula] nvarchar(15) NOT NULL,
        [ClienteId] uniqueidentifier NULL,
        [Proveedor] nvarchar(30) NOT NULL,
        [Score] int NOT NULL,
        [CantidadCuentas] int NOT NULL DEFAULT 0,
        [RespuestaCruda] nvarchar(max) NULL,
        [FechaConsulta] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioConsultaId] uniqueidentifier NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_ConsultasExternasBuro] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ConsultasExternasBuro_Score] CHECK ([Score] BETWEEN 150 AND 950),
        CONSTRAINT [FK_ConsultasExternasBuro_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConsultasExternasBuro_Usuarios_UsuarioConsultaId] FOREIGN KEY ([UsuarioConsultaId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811213147_Fase13_ConsultasExternasBuro'
)
BEGIN
    CREATE INDEX [IX_ConsultasExternasBuro_ClienteId] ON [ConsultasExternasBuro] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811213147_Fase13_ConsultasExternasBuro'
)
BEGIN
    CREATE INDEX [IX_ConsultasExternasBuro_NumeroCedula_FechaConsulta] ON [ConsultasExternasBuro] ([NumeroCedula], [FechaConsulta]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811213147_Fase13_ConsultasExternasBuro'
)
BEGIN
    CREATE INDEX [IX_ConsultasExternasBuro_UsuarioConsultaId] ON [ConsultasExternasBuro] ([UsuarioConsultaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260811213147_Fase13_ConsultasExternasBuro'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260811213147_Fase13_ConsultasExternasBuro', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    ALTER TABLE [Solicitudes] ADD [RazonRechazoId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    ALTER TABLE [PoliticasCredito] ADD [MotivoCambio] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    CREATE TABLE [RazonesRechazo] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(150) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_RazonesRechazo] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] ON;
    EXEC(N'INSERT INTO [Permisos] ([Id], [Activo], [Codigo], [Descripcion], [Modulo], [Nombre])
    VALUES (10, CAST(1 AS bit), N''Politica.Configurar'', NULL, N''Politica'', N''Configurar política de crédito'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    EXEC(N'UPDATE [PoliticasCredito] SET [MotivoCambio] = NULL
    WHERE [Id] = ''25000000-0000-0000-0000-000000000001'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'FechaCreacion', N'Nombre') AND [object_id] = OBJECT_ID(N'[RazonesRechazo]'))
        SET IDENTITY_INSERT [RazonesRechazo] ON;
    EXEC(N'INSERT INTO [RazonesRechazo] ([Id], [Activo], [FechaCreacion], [Nombre])
    VALUES (1, CAST(1 AS bit), ''2026-01-01T00:00:00.0000000Z'', N''Buró de crédito desfavorable''),
    (2, CAST(1 AS bit), ''2026-01-01T00:00:00.0000000Z'', N''Capacidad de pago insuficiente''),
    (3, CAST(1 AS bit), ''2026-01-01T00:00:00.0000000Z'', N''Documentación incompleta o inconsistente''),
    (4, CAST(1 AS bit), ''2026-01-01T00:00:00.0000000Z'', N''No cumple política interna de crédito''),
    (5, CAST(1 AS bit), ''2026-01-01T00:00:00.0000000Z'', N''Referencias no verificables''),
    (6, CAST(1 AS bit), ''2026-01-01T00:00:00.0000000Z'', N''Desistimiento del socio''),
    (7, CAST(1 AS bit), ''2026-01-01T00:00:00.0000000Z'', N''Otro'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'FechaCreacion', N'Nombre') AND [object_id] = OBJECT_ID(N'[RazonesRechazo]'))
        SET IDENTITY_INSERT [RazonesRechazo] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] ON;
    EXEC(N'INSERT INTO [RolesPermisos] ([PermisoId], [RolId], [FechaAsignacion])
    VALUES (10, 5, ''2026-08-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    CREATE INDEX [IX_Solicitudes_RazonRechazoId] ON [Solicitudes] ([RazonRechazoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RazonesRechazo_Nombre] ON [RazonesRechazo] ([Nombre]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    ALTER TABLE [Solicitudes] ADD CONSTRAINT [FK_Solicitudes_RazonesRechazo_RazonRechazoId] FOREIGN KEY ([RazonRechazoId]) REFERENCES [RazonesRechazo] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000553_Fase13_PoliticaCreditoConfigurable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260812000553_Fase13_PoliticaCreditoConfigurable', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812000719_Fase12_RazonesRechazo'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260812000719_Fase12_RazonesRechazo', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812001833_Fase13_QuitarMontoMaximoSinComite'
)
BEGIN
    DECLARE @var28 nvarchar(max);
    SELECT @var28 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PoliticasCredito]') AND [c].[name] = N'MontoMaximoSinComite');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [PoliticasCredito] DROP CONSTRAINT ' + @var28 + ';');
    ALTER TABLE [PoliticasCredito] DROP COLUMN [MontoMaximoSinComite];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812001833_Fase13_QuitarMontoMaximoSinComite'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260812001833_Fase13_QuitarMontoMaximoSinComite', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812013528_Fase14_ExclusionCuentasBuroCapacidad'
)
BEGIN
    CREATE TABLE [CuentasExcluidasCarga] (
        [CapacidadPagoId] uniqueidentifier NOT NULL,
        [CuentaBuroId] uniqueidentifier NOT NULL,
        [CuotaExcluida] decimal(18,2) NOT NULL,
        [Motivo] nvarchar(300) NOT NULL,
        CONSTRAINT [PK_CuentasExcluidasCarga] PRIMARY KEY ([CapacidadPagoId], [CuentaBuroId]),
        CONSTRAINT [FK_CuentasExcluidasCarga_CapacidadPago_CapacidadPagoId] FOREIGN KEY ([CapacidadPagoId]) REFERENCES [CapacidadPago] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CuentasExcluidasCarga_CuentasBuro_CuentaBuroId] FOREIGN KEY ([CuentaBuroId]) REFERENCES [CuentasBuro] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812013528_Fase14_ExclusionCuentasBuroCapacidad'
)
BEGIN
    CREATE INDEX [IX_CuentasExcluidasCarga_CuentaBuroId] ON [CuentasExcluidasCarga] ([CuentaBuroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812013528_Fase14_ExclusionCuentasBuroCapacidad'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260812013528_Fase14_ExclusionCuentasBuroCapacidad', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [AdministraFondosPublicos] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [CategoriaRiesgoId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [EnListaSospechosos] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [EsGubernamental] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [EsPep] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [FechaFinExposicionPep] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [FechaInicioExposicionPep] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [FechaMarcadoSospechoso] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [FechaRetiro] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [LimiteCredito] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [NotaSospechoso] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [Rnc] nvarchar(15) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [TipoPep] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD [UsuarioMarcadoSospechosoId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ClasificacionesPrestamo] ADD [PorcentajeCubierto] decimal(9,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [ActivoEfectivo] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [ActivoInmueble] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [ActivoMueble] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [GastoVivienda] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [PasivoHipotecario] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [PasivoObligatorio] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [PasivoOtro] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD [TipoViviendaId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE TABLE [CategoriasRiesgoCliente] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Orden] int NOT NULL DEFAULT 0,
        CONSTRAINT [PK_CategoriasRiesgoCliente] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE TABLE [TiposVivienda] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Orden] int NOT NULL DEFAULT 0,
        CONSTRAINT [PK_TiposVivienda] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[CategoriasRiesgoCliente]'))
        SET IDENTITY_INSERT [CategoriasRiesgoCliente] ON;
    EXEC(N'INSERT INTO [CategoriasRiesgoCliente] ([Id], [Activo], [Codigo], [Nombre], [Orden])
    VALUES (1, CAST(1 AS bit), N''BAJO'', N''Bajo'', 1),
    (2, CAST(1 AS bit), N''MEDIO'', N''Medio'', 2),
    (3, CAST(1 AS bit), N''ALTO'', N''Alto'', 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[CategoriasRiesgoCliente]'))
        SET IDENTITY_INSERT [CategoriasRiesgoCliente] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'UPDATE [ClasificacionesPrestamo] SET [PorcentajeCubierto] = NULL
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'UPDATE [ClasificacionesPrestamo] SET [PorcentajeCubierto] = NULL
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'UPDATE [ClasificacionesPrestamo] SET [PorcentajeCubierto] = NULL
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'UPDATE [ClasificacionesPrestamo] SET [PorcentajeCubierto] = NULL
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'UPDATE [ClasificacionesPrestamo] SET [PorcentajeCubierto] = NULL
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[TiposVivienda]'))
        SET IDENTITY_INSERT [TiposVivienda] ON;
    EXEC(N'INSERT INTO [TiposVivienda] ([Id], [Activo], [Codigo], [Nombre], [Orden])
    VALUES (1, CAST(1 AS bit), N''PROPIA'', N''Propia'', 1),
    (2, CAST(1 AS bit), N''FAMILIAR'', N''Familiar'', 2),
    (3, CAST(1 AS bit), N''ALQUILADA'', N''Alquilada'', 3),
    (4, CAST(1 AS bit), N''OTRA'', N''Otra'', 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Nombre', N'Orden') AND [object_id] = OBJECT_ID(N'[TiposVivienda]'))
        SET IDENTITY_INSERT [TiposVivienda] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Codigo', N'Descripcion', N'GrupoIndicadorId', N'ModeloScoringId', N'Nombre', N'Orden', N'OrigenDatoId', N'PuntajeMaximo', N'ReglaAplicabilidad', N'TipoDato', N'TipoResolucion', N'UnidadNatural') AND [object_id] = OBJECT_ID(N'[VariablesScoring]'))
        SET IDENTITY_INSERT [VariablesScoring] ON;
    EXEC(N'INSERT INTO [VariablesScoring] ([Id], [Activa], [Codigo], [Descripcion], [GrupoIndicadorId], [ModeloScoringId], [Nombre], [Orden], [OrigenDatoId], [PuntajeMaximo], [ReglaAplicabilidad], [TipoDato], [TipoResolucion], [UnidadNatural])
    VALUES (''22000000-0000-0000-0000-00000000000f'', CAST(0 AS bit), N''PATRIMONIO_NETO'', N''(Efectivo + muebles + inmuebles) − (pasivos) declarado en el expediente. Foto de stock, complementa a EXCEDENTE_INGRESOS_GASTOS que mide flujo. Candidata inactiva — activar y calibrar tramos antes de usar.'', ''21000000-0000-0000-0000-00000000000a'', ''20000000-0000-0000-0000-000000000001'', N''Patrimonio neto declarado'', 4, 1, 5.0, 1, 1, 1, N''RD$ patrimonio neto''),
    (''22000000-0000-0000-0000-000000000010'', CAST(0 AS bit), N''ANTIGUEDAD_SOCIO'', N''Meses desde Cliente.FechaRegistro. Lealtad/antigüedad interna — distinta de MESES_EXPERIENCIA_CREDITICIA, que es antigüedad en el buró externo. Candidata inactiva — activar y calibrar tramos antes de usar.'', ''21000000-0000-0000-0000-00000000000c'', ''20000000-0000-0000-0000-000000000001'', N''Antigüedad como socio'', 4, 1, 3.0, 1, 1, 1, N''meses''),
    (''22000000-0000-0000-0000-000000000011'', CAST(0 AS bit), N''TIPO_VIVIENDA'', N''Propia/familiar/alquilada, declarado en el expediente. Estabilidad residencial, complementa a SITUACION_LABORAL. Candidata inactiva — activar y calibrar tramos antes de usar.'', ''21000000-0000-0000-0000-00000000000c'', ''20000000-0000-0000-0000-000000000001'', N''Tipo de vivienda'', 5, 1, 2.0, 1, 2, 1, N''tipo de vivienda'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Codigo', N'Descripcion', N'GrupoIndicadorId', N'ModeloScoringId', N'Nombre', N'Orden', N'OrigenDatoId', N'PuntajeMaximo', N'ReglaAplicabilidad', N'TipoDato', N'TipoResolucion', N'UnidadNatural') AND [object_id] = OBJECT_ID(N'[VariablesScoring]'))
        SET IDENTITY_INSERT [VariablesScoring] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Etiqueta', N'LimiteInferior', N'LimiteSuperior', N'Orden', N'Puntaje', N'Tipo', N'ValorCategorico', N'VariableScoringId') AND [object_id] = OBJECT_ID(N'[TramosScoring]'))
        SET IDENTITY_INSERT [TramosScoring] ON;
    EXEC(N'INSERT INTO [TramosScoring] ([Id], [Etiqueta], [LimiteInferior], [LimiteSuperior], [Orden], [Puntaje], [Tipo], [ValorCategorico], [VariableScoringId])
    VALUES (''23000000-0000-0000-0000-000000000040'', N''Patrimonio negativo'', -1000000000.0, 0.0, 1, 0.0, 1, NULL, ''22000000-0000-0000-0000-00000000000f''),
    (''23000000-0000-0000-0000-000000000041'', N''Bajo'', 0.0, 50000.0, 2, 1.0, 1, NULL, ''22000000-0000-0000-0000-00000000000f''),
    (''23000000-0000-0000-0000-000000000042'', N''Moderado'', 50000.0, 200000.0, 3, 3.0, 1, NULL, ''22000000-0000-0000-0000-00000000000f''),
    (''23000000-0000-0000-0000-000000000043'', N''Alto'', 200000.0, NULL, 4, 5.0, 1, NULL, ''22000000-0000-0000-0000-00000000000f''),
    (''23000000-0000-0000-0000-000000000044'', N''Menos de 1 año'', 0.0, 12.0, 1, 0.0, 1, NULL, ''22000000-0000-0000-0000-000000000010''),
    (''23000000-0000-0000-0000-000000000045'', N''1 a 3 años'', 12.0, 36.0, 2, 1.0, 1, NULL, ''22000000-0000-0000-0000-000000000010''),
    (''23000000-0000-0000-0000-000000000046'', N''3 a 7 años'', 36.0, 84.0, 3, 2.0, 1, NULL, ''22000000-0000-0000-0000-000000000010''),
    (''23000000-0000-0000-0000-000000000047'', N''7 años o más'', 84.0, NULL, 4, 3.0, 1, NULL, ''22000000-0000-0000-0000-000000000010''),
    (''23000000-0000-0000-0000-000000000048'', N''Vivienda propia'', NULL, NULL, 1, 2.0, 2, N''PROPIA'', ''22000000-0000-0000-0000-000000000011''),
    (''23000000-0000-0000-0000-000000000049'', N''Vivienda familiar'', NULL, NULL, 2, 1.0, 2, N''FAMILIAR'', ''22000000-0000-0000-0000-000000000011''),
    (''23000000-0000-0000-0000-00000000004a'', N''Vivienda alquilada'', NULL, NULL, 3, 0.0, 2, N''ALQUILADA'', ''22000000-0000-0000-0000-000000000011''),
    (''23000000-0000-0000-0000-00000000004b'', N''Otra'', NULL, NULL, 4, 0.0, 2, N''OTRA'', ''22000000-0000-0000-0000-000000000011'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Etiqueta', N'LimiteInferior', N'LimiteSuperior', N'Orden', N'Puntaje', N'Tipo', N'ValorCategorico', N'VariableScoringId') AND [object_id] = OBJECT_ID(N'[TramosScoring]'))
        SET IDENTITY_INSERT [TramosScoring] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE INDEX [IX_Clientes_CategoriaRiesgoId] ON [Clientes] ([CategoriaRiesgoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE INDEX [IX_Clientes_EnListaSospechosos] ON [Clientes] ([EnListaSospechosos]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE INDEX [IX_Clientes_EsPep] ON [Clientes] ([EsPep]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE INDEX [IX_Clientes_Rnc] ON [Clientes] ([Rnc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE INDEX [IX_Clientes_UsuarioMarcadoSospechosoId] ON [Clientes] ([UsuarioMarcadoSospechosoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_LimiteCredito] CHECK ([LimiteCredito] IS NULL OR [LimiteCredito] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_TipoPep] CHECK ([TipoPep] IS NULL OR [TipoPep] BETWEEN 1 AND 4)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE INDEX [IX_ActividadesEconomicas_TipoViviendaId] ON [ActividadesEconomicas] ([TipoViviendaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    EXEC(N'ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [CK_ActividadesEconomicas_Patrimonio] CHECK ([ActivoEfectivo] >= 0 AND [ActivoMueble] >= 0 AND [ActivoInmueble] >= 0 AND [PasivoObligatorio] >= 0 AND [PasivoHipotecario] >= 0 AND [PasivoOtro] >= 0 AND [GastoVivienda] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CategoriasRiesgoCliente_Codigo] ON [CategoriasRiesgoCliente] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TiposVivienda_Codigo] ON [TiposVivienda] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [ActividadesEconomicas] ADD CONSTRAINT [FK_ActividadesEconomicas_TiposVivienda_TipoViviendaId] FOREIGN KEY ([TipoViviendaId]) REFERENCES [TiposVivienda] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD CONSTRAINT [FK_Clientes_CategoriasRiesgoCliente_CategoriaRiesgoId] FOREIGN KEY ([CategoriaRiesgoId]) REFERENCES [CategoriasRiesgoCliente] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    ALTER TABLE [Clientes] ADD CONSTRAINT [FK_Clientes_Usuarios_UsuarioMarcadoSospechosoId] FOREIGN KEY ([UsuarioMarcadoSospechosoId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260812194123_Fase15_ComplianceKycYPatrimonioSolicitante', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE TABLE [DescuentosAutomaticos] (
        [Id] uniqueidentifier NOT NULL,
        [PrestamoId] uniqueidentifier NOT NULL,
        [Origen] int NOT NULL,
        [NombreEmpleadorOBanco] nvarchar(150) NULL,
        [NumeroCuentaOReferencia] nvarchar(50) NULL,
        [Monto] decimal(18,2) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [FechaInicio] date NOT NULL,
        [FechaFin] date NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        [FechaModificacion] datetime2 NULL,
        [UsuarioModificacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_DescuentosAutomaticos] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DescuentosAutomaticos_Fechas] CHECK ([FechaFin] IS NULL OR [FechaFin] >= [FechaInicio]),
        CONSTRAINT [CK_DescuentosAutomaticos_Monto] CHECK ([Monto] > 0),
        CONSTRAINT [CK_DescuentosAutomaticos_Origen] CHECK ([Origen] BETWEEN 1 AND 2),
        CONSTRAINT [FK_DescuentosAutomaticos_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DescuentosAutomaticos_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DescuentosAutomaticos_Usuarios_UsuarioModificacionId] FOREIGN KEY ([UsuarioModificacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE TABLE [HistorialCambios] (
        [Id] uniqueidentifier NOT NULL,
        [EntidadTipo] nvarchar(50) NOT NULL,
        [EntidadId] uniqueidentifier NOT NULL,
        [Campo] nvarchar(100) NOT NULL,
        [ValorAnterior] nvarchar(500) NULL,
        [ValorNuevo] nvarchar(500) NULL,
        [Fecha] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioId] uniqueidentifier NOT NULL,
        [Motivo] nvarchar(500) NULL,
        CONSTRAINT [PK_HistorialCambios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HistorialCambios_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] ON;
    EXEC(N'INSERT INTO [Permisos] ([Id], [Activo], [Codigo], [Descripcion], [Modulo], [Nombre])
    VALUES (11, CAST(1 AS bit), N''Cliente.MarcarSospechoso'', NULL, N''Cliente'', N''Marcar/desmarcar cliente en lista de sospechosos (AML)'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] ON;
    EXEC(N'INSERT INTO [RolesPermisos] ([PermisoId], [RolId], [FechaAsignacion])
    VALUES (11, 2, ''2026-08-01T00:00:00.0000000Z''),
    (11, 5, ''2026-08-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE INDEX [IX_DescuentosAutomaticos_Activo] ON [DescuentosAutomaticos] ([Activo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE INDEX [IX_DescuentosAutomaticos_PrestamoId] ON [DescuentosAutomaticos] ([PrestamoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE INDEX [IX_DescuentosAutomaticos_UsuarioCreacionId] ON [DescuentosAutomaticos] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE INDEX [IX_DescuentosAutomaticos_UsuarioModificacionId] ON [DescuentosAutomaticos] ([UsuarioModificacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE INDEX [IX_HistorialCambios_EntidadTipo_EntidadId_Fecha] ON [HistorialCambios] ([EntidadTipo], [EntidadId], [Fecha]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    CREATE INDEX [IX_HistorialCambios_UsuarioId] ON [HistorialCambios] ([UsuarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260812205035_Fase16_DescuentoAutomaticoHistorialYPatrimonioRelacionados', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    ALTER TABLE [TiposProducto] ADD [TasaMoratoriaDefecto] decimal(9,4) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    ALTER TABLE [Seguros] ADD [ConfiguracionCargoSeguroId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    ALTER TABLE [Cuotas] ADD [CargoTotal] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE TABLE [EmpresasProveedoras] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(150) NOT NULL,
        [Rnc] nvarchar(20) NULL,
        [TipoEmpresa] int NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_EmpresasProveedoras] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_EmpresasProveedoras_TipoEmpresa] CHECK ([TipoEmpresa] BETWEEN 1 AND 3)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE TABLE [TiposCargoSeguro] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [EsSeguro] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_TiposCargoSeguro] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE TABLE [ConfiguracionesCargoSeguro] (
        [Id] int NOT NULL IDENTITY,
        [TipoCargoSeguroId] int NOT NULL,
        [EmpresaProveedoraId] int NOT NULL,
        [Porcentaje] decimal(9,4) NOT NULL,
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_ConfiguracionesCargoSeguro] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ConfiguracionesCargoSeguro_Porcentaje] CHECK ([Porcentaje] >= 0 AND [Porcentaje] <= 100),
        CONSTRAINT [FK_ConfiguracionesCargoSeguro_EmpresasProveedoras_EmpresaProveedoraId] FOREIGN KEY ([EmpresaProveedoraId]) REFERENCES [EmpresasProveedoras] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConfiguracionesCargoSeguro_TiposCargoSeguro_TipoCargoSeguroId] FOREIGN KEY ([TipoCargoSeguroId]) REFERENCES [TiposCargoSeguro] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE TABLE [Cargos] (
        [Id] uniqueidentifier NOT NULL,
        [CondicionCreditoId] uniqueidentifier NOT NULL,
        [Nombre] nvarchar(150) NOT NULL,
        [MontoMensual] decimal(18,2) NOT NULL DEFAULT 0.0,
        [ConfiguracionCargoSeguroId] int NULL,
        [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UsuarioCreacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_Cargos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Cargos_CondicionesCredito_CondicionCreditoId] FOREIGN KEY ([CondicionCreditoId]) REFERENCES [CondicionesCredito] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Cargos_ConfiguracionesCargoSeguro_ConfiguracionCargoSeguroId] FOREIGN KEY ([ConfiguracionCargoSeguroId]) REFERENCES [ConfiguracionesCargoSeguro] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Cargos_Usuarios_UsuarioCreacionId] FOREIGN KEY ([UsuarioCreacionId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE TABLE [ProductosCargoSeguro] (
        [Id] int NOT NULL IDENTITY,
        [TipoProductoId] int NOT NULL,
        [ConfiguracionCargoSeguroId] int NOT NULL,
        [Obligatorio] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_ProductosCargoSeguro] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProductosCargoSeguro_ConfiguracionesCargoSeguro_ConfiguracionCargoSeguroId] FOREIGN KEY ([ConfiguracionCargoSeguroId]) REFERENCES [ConfiguracionesCargoSeguro] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProductosCargoSeguro_TiposProducto_TipoProductoId] FOREIGN KEY ([TipoProductoId]) REFERENCES [TiposProducto] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'FechaCreacion', N'Nombre', N'Rnc', N'TipoEmpresa') AND [object_id] = OBJECT_ID(N'[EmpresasProveedoras]'))
        SET IDENTITY_INSERT [EmpresasProveedoras] ON;
    EXEC(N'INSERT INTO [EmpresasProveedoras] ([Id], [Activo], [FechaCreacion], [Nombre], [Rnc], [TipoEmpresa])
    VALUES (1, CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''Seguros Universal, S.A.'', NULL, 1),
    (2, CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''La Colonial de Seguros, S.A.'', NULL, 1),
    (3, CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''Seguros Reservas, S.A.'', NULL, 1),
    (4, CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''Notaría interna — gastos legales'', NULL, 2),
    (5, CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''Institución propia — cargos administrativos'', NULL, 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'FechaCreacion', N'Nombre', N'Rnc', N'TipoEmpresa') AND [object_id] = OBJECT_ID(N'[EmpresasProveedoras]'))
        SET IDENTITY_INSERT [EmpresasProveedoras] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] ON;
    EXEC(N'INSERT INTO [Permisos] ([Id], [Activo], [Codigo], [Descripcion], [Modulo], [Nombre])
    VALUES (12, CAST(1 AS bit), N''Producto.Administrar'', NULL, N''Producto'', N''Administrar productos de crédito''),
    (13, CAST(1 AS bit), N''CargoSeguro.Administrar'', NULL, N''CargoSeguro'', N''Administrar mantenimiento de cargos y seguros''),
    (14, CAST(1 AS bit), N''Cobranza.Ver'', NULL, N''Cobranza'', N''Ver cola de cobranza y préstamos''),
    (15, CAST(1 AS bit), N''Cobranza.RegistrarPago'', NULL, N''Cobranza'', N''Registrar pago de una cuota''),
    (16, CAST(1 AS bit), N''Cobranza.Gestionar'', NULL, N''Cobranza'', N''Gestionar cobranza (notas, promesas de pago)''),
    (17, CAST(1 AS bit), N''Renegociacion.Gestionar'', NULL, N''Renegociacion'', N''Gestionar renegociación de préstamos''),
    (18, CAST(1 AS bit), N''Reporteria.Ver'', NULL, N''Reporteria'', N''Ver reportería histórica''),
    (19, CAST(1 AS bit), N''Rol.Administrar'', NULL, N''Rol'', N''Dar de alta o inactivar roles''),
    (20, CAST(1 AS bit), N''Prestamo.Ver'', NULL, N''Prestamo'', N''Ver préstamos desembolsados''),
    (21, CAST(1 AS bit), N''Desembolso.Ejecutar'', NULL, N''Desembolso'', N''Ejecutar un desembolso ya autorizado'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Modulo', N'Nombre') AND [object_id] = OBJECT_ID(N'[Permisos]'))
        SET IDENTITY_INSERT [Permisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Descripcion] = N''Configura catálogos, productos, cargos/seguros, modelo de scoring, roles y usuarios.''
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [Activo], [Codigo], [Descripcion], [Nombre])
    VALUES (6, CAST(1 AS bit), N''COBRADOR'', N''Gestiona la cola de mora, registra pagos y da seguimiento a promesas de pago.'', N''Gestor de cobranza''),
    (7, CAST(1 AS bit), N''CAJERO'', N''Ejecuta desembolsos ya autorizados; no decide sobre solicitudes.'', N''Cajero / Ejecutor de desembolso'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsSeguro', N'FechaCreacion', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposCargoSeguro]'))
        SET IDENTITY_INSERT [TiposCargoSeguro] ON;
    EXEC(N'INSERT INTO [TiposCargoSeguro] ([Id], [Activo], [Codigo], [EsSeguro], [FechaCreacion], [Nombre])
    VALUES (1, CAST(1 AS bit), N''SEGURO_DESGRAVAMEN'', CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''Seguro de desgravamen (vida)''),
    (2, CAST(1 AS bit), N''SEGURO_INCENDIO'', CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''Seguro contra incendio (bien inmueble)''),
    (3, CAST(1 AS bit), N''SEGURO_VEHICULO'', CAST(1 AS bit), ''2026-08-01T00:00:00.0000000Z'', N''Seguro del vehículo financiado'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'EsSeguro', N'FechaCreacion', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposCargoSeguro]'))
        SET IDENTITY_INSERT [TiposCargoSeguro] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FechaCreacion', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposCargoSeguro]'))
        SET IDENTITY_INSERT [TiposCargoSeguro] ON;
    EXEC(N'INSERT INTO [TiposCargoSeguro] ([Id], [Activo], [Codigo], [FechaCreacion], [Nombre])
    VALUES (4, CAST(1 AS bit), N''COMISION_APERTURA'', ''2026-08-01T00:00:00.0000000Z'', N''Comisión de apertura''),
    (5, CAST(1 AS bit), N''GASTOS_LEGALES'', ''2026-08-01T00:00:00.0000000Z'', N''Gastos legales / notariales''),
    (6, CAST(1 AS bit), N''GASTOS_COBRANZA'', ''2026-08-01T00:00:00.0000000Z'', N''Gastos administrativos de cobranza'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Codigo', N'FechaCreacion', N'Nombre') AND [object_id] = OBJECT_ID(N'[TiposCargoSeguro]'))
        SET IDENTITY_INSERT [TiposCargoSeguro] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    EXEC(N'UPDATE [TiposProducto] SET [TasaMoratoriaDefecto] = 36.0
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    EXEC(N'UPDATE [TiposProducto] SET [TasaMoratoriaDefecto] = 30.0
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    EXEC(N'UPDATE [TiposProducto] SET [TasaMoratoriaDefecto] = 18.0
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    EXEC(N'UPDATE [TiposProducto] SET [TasaMoratoriaDefecto] = 24.0
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'EmpresaProveedoraId', N'FechaCreacion', N'Porcentaje', N'TipoCargoSeguroId') AND [object_id] = OBJECT_ID(N'[ConfiguracionesCargoSeguro]'))
        SET IDENTITY_INSERT [ConfiguracionesCargoSeguro] ON;
    EXEC(N'INSERT INTO [ConfiguracionesCargoSeguro] ([Id], [Activo], [EmpresaProveedoraId], [FechaCreacion], [Porcentaje], [TipoCargoSeguroId])
    VALUES (1, CAST(1 AS bit), 1, ''2026-08-01T00:00:00.0000000Z'', 0.6, 1),
    (2, CAST(1 AS bit), 2, ''2026-08-01T00:00:00.0000000Z'', 0.55, 1),
    (3, CAST(1 AS bit), 1, ''2026-08-01T00:00:00.0000000Z'', 0.3, 2),
    (4, CAST(1 AS bit), 3, ''2026-08-01T00:00:00.0000000Z'', 1.2, 3),
    (5, CAST(1 AS bit), 5, ''2026-08-01T00:00:00.0000000Z'', 1.0, 4),
    (6, CAST(1 AS bit), 4, ''2026-08-01T00:00:00.0000000Z'', 0.5, 5),
    (7, CAST(1 AS bit), 5, ''2026-08-01T00:00:00.0000000Z'', 0.25, 6)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'EmpresaProveedoraId', N'FechaCreacion', N'Porcentaje', N'TipoCargoSeguroId') AND [object_id] = OBJECT_ID(N'[ConfiguracionesCargoSeguro]'))
        SET IDENTITY_INSERT [ConfiguracionesCargoSeguro] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] ON;
    EXEC(N'INSERT INTO [RolesPermisos] ([PermisoId], [RolId], [FechaAsignacion])
    VALUES (17, 2, ''2026-08-01T00:00:00.0000000Z''),
    (18, 2, ''2026-08-01T00:00:00.0000000Z''),
    (14, 3, ''2026-08-01T00:00:00.0000000Z''),
    (18, 3, ''2026-08-01T00:00:00.0000000Z''),
    (20, 3, ''2026-08-01T00:00:00.0000000Z''),
    (21, 3, ''2026-08-01T00:00:00.0000000Z''),
    (18, 4, ''2026-08-01T00:00:00.0000000Z''),
    (12, 5, ''2026-08-01T00:00:00.0000000Z''),
    (13, 5, ''2026-08-01T00:00:00.0000000Z''),
    (14, 5, ''2026-08-01T00:00:00.0000000Z''),
    (15, 5, ''2026-08-01T00:00:00.0000000Z''),
    (16, 5, ''2026-08-01T00:00:00.0000000Z''),
    (17, 5, ''2026-08-01T00:00:00.0000000Z''),
    (18, 5, ''2026-08-01T00:00:00.0000000Z''),
    (19, 5, ''2026-08-01T00:00:00.0000000Z''),
    (20, 5, ''2026-08-01T00:00:00.0000000Z''),
    (21, 5, ''2026-08-01T00:00:00.0000000Z''),
    (14, 6, ''2026-08-01T00:00:00.0000000Z''),
    (15, 6, ''2026-08-01T00:00:00.0000000Z''),
    (16, 6, ''2026-08-01T00:00:00.0000000Z''),
    (20, 6, ''2026-08-01T00:00:00.0000000Z''),
    (20, 7, ''2026-08-01T00:00:00.0000000Z''),
    (21, 7, ''2026-08-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PermisoId', N'RolId', N'FechaAsignacion') AND [object_id] = OBJECT_ID(N'[RolesPermisos]'))
        SET IDENTITY_INSERT [RolesPermisos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE INDEX [IX_Seguros_ConfiguracionCargoSeguroId] ON [Seguros] ([ConfiguracionCargoSeguroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE INDEX [IX_Cargos_CondicionCreditoId] ON [Cargos] ([CondicionCreditoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE INDEX [IX_Cargos_ConfiguracionCargoSeguroId] ON [Cargos] ([ConfiguracionCargoSeguroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE INDEX [IX_Cargos_UsuarioCreacionId] ON [Cargos] ([UsuarioCreacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE INDEX [IX_ConfiguracionesCargoSeguro_EmpresaProveedoraId] ON [ConfiguracionesCargoSeguro] ([EmpresaProveedoraId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ConfiguracionesCargoSeguro_TipoCargoSeguroId_EmpresaProveedoraId] ON [ConfiguracionesCargoSeguro] ([TipoCargoSeguroId], [EmpresaProveedoraId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EmpresasProveedoras_Nombre] ON [EmpresasProveedoras] ([Nombre]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE INDEX [IX_ProductosCargoSeguro_ConfiguracionCargoSeguroId] ON [ProductosCargoSeguro] ([ConfiguracionCargoSeguroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProductosCargoSeguro_TipoProductoId_ConfiguracionCargoSeguroId] ON [ProductosCargoSeguro] ([TipoProductoId], [ConfiguracionCargoSeguroId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TiposCargoSeguro_Codigo] ON [TiposCargoSeguro] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    ALTER TABLE [Seguros] ADD CONSTRAINT [FK_Seguros_ConfiguracionesCargoSeguro_ConfiguracionCargoSeguroId] FOREIGN KEY ([ConfiguracionCargoSeguroId]) REFERENCES [ConfiguracionesCargoSeguro] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813041848_Fase17_ProductosCargosSegurosRoles'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260813041848_Fase17_ProductosCargosSegurosRoles', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    ALTER TABLE [Clientes] DROP CONSTRAINT [CK_Clientes_EstadoCivil];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    ALTER TABLE [Clientes] DROP CONSTRAINT [CK_Clientes_Sexo];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    DECLARE @var29 nvarchar(max);
    SELECT @var29 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'Sexo');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var29 + ';');
    ALTER TABLE [Clientes] ALTER COLUMN [Sexo] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    DECLARE @var30 nvarchar(max);
    SELECT @var30 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'FechaNacimiento');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var30 + ';');
    ALTER TABLE [Clientes] ALTER COLUMN [FechaNacimiento] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    DECLARE @var31 nvarchar(max);
    SELECT @var31 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'EstadoCivil');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var31 + ';');
    ALTER TABLE [Clientes] ALTER COLUMN [EstadoCivil] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    ALTER TABLE [Clientes] ADD [TipoPersona] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_EstadoCivil] CHECK ([EstadoCivil] IS NULL OR [EstadoCivil] BETWEEN 1 AND 5)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_Sexo] CHECK ([Sexo] IS NULL OR [Sexo] BETWEEN 1 AND 2)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_TipoPersona] CHECK ([TipoPersona] BETWEEN 1 AND 2)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    EXEC(N'ALTER TABLE [Clientes] ADD CONSTRAINT [CK_Clientes_TipoPersona_TipoDocumento] CHECK (([TipoPersona] = 1 AND [TipoDocumento] IN (1, 2)) OR ([TipoPersona] = 2 AND [TipoDocumento] = 3))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260813134633_Fase18_PersonaFisicaJuridica'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260813134633_Fase18_PersonaFisicaJuridica', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    ALTER TABLE [Prestamos] ADD [EsReenganchado] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    ALTER TABLE [Prestamos] ADD [PrestamoAnteriorId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    ALTER TABLE [CondicionesCredito] ADD [EsLineaCredito] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    ALTER TABLE [CondicionesCredito] ADD [Flexibilizado] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    ALTER TABLE [Cargos] ADD [EsExterno] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    ALTER TABLE [Cargos] ADD [Porcentaje] decimal(9,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    CREATE INDEX [IX_Prestamos_PrestamoAnteriorId] ON [Prestamos] ([PrestamoAnteriorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    ALTER TABLE [Prestamos] ADD CONSTRAINT [FK_Prestamos_Prestamos_PrestamoAnteriorId] FOREIGN KEY ([PrestamoAnteriorId]) REFERENCES [Prestamos] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260819160225_Fase19_CamposSolicitudDesdeAdvansys', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [AnioConstruccion] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [Asegurada] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [Aseguradora] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [CarpetaImagenes] nvarchar(260) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [DireccionPropiedad] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [EsNueva] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [FechaPoliza] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [FechaRecibida] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [GaranteId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [IdAlterno] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [Notas] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [NumeroPoliza] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [NumeroRegistro] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [Propietario] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD [VencePoliza] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE TABLE [GarantiasInmueble] (
        [Id] uniqueidentifier NOT NULL,
        [GarantiaId] uniqueidentifier NOT NULL,
        [NumeroSolar] nvarchar(30) NULL,
        [NumeroManzana] nvarchar(30) NULL,
        [Porcion] nvarchar(30) NULL,
        [NumeroLibro] nvarchar(30) NULL,
        [NumeroFolio] nvarchar(30) NULL,
        [ProvinciaId] int NULL,
        [MunicipioId] int NULL,
        [PropiedadesVivienda] nvarchar(100) NULL,
        [EstadoVivienda] nvarchar(100) NULL,
        [Extension] decimal(18,2) NULL,
        [Parcela] nvarchar(30) NULL,
        [DistritoCatastral] nvarchar(30) NULL,
        [Limites] nvarchar(500) NULL,
        [ValorTerreno] decimal(18,2) NULL,
        [AreaTerreno] decimal(18,2) NULL,
        [ValorConstruccion] decimal(18,2) NULL,
        [AreaConstruccion] decimal(18,2) NULL,
        CONSTRAINT [PK_GarantiasInmueble] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GarantiasInmueble_Garantias_GarantiaId] FOREIGN KEY ([GarantiaId]) REFERENCES [Garantias] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_GarantiasInmueble_Municipios_MunicipioId] FOREIGN KEY ([MunicipioId]) REFERENCES [Municipios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_GarantiasInmueble_Provincias_ProvinciaId] FOREIGN KEY ([ProvinciaId]) REFERENCES [Provincias] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE TABLE [GarantiasVehiculo] (
        [Id] uniqueidentifier NOT NULL,
        [GarantiaId] uniqueidentifier NOT NULL,
        [Tipo] nvarchar(50) NULL,
        [Marca] nvarchar(50) NULL,
        [Modelo] nvarchar(50) NULL,
        [Color] nvarchar(30) NULL,
        [Anio] int NULL,
        [Chasis] nvarchar(50) NULL,
        [NumeroMotor] nvarchar(50) NULL,
        [NumeroSerie] nvarchar(50) NULL,
        [EmisionMatricula] date NULL,
        [Placa] nvarchar(20) NULL,
        [Puertas] int NULL,
        [Pasajeros] int NULL,
        [Cilindros] int NULL,
        [DuenoMatricula] nvarchar(150) NULL,
        [CedulaDuenoMatricula] nvarchar(20) NULL,
        [EsPropio] bit NOT NULL,
        [NombreVendedor] nvarchar(150) NULL,
        [DireccionVendedor] nvarchar(200) NULL,
        [CedulaVendedor] nvarchar(20) NULL,
        [RncPersonaFisicaVendedor] bit NOT NULL,
        [FinanciadoPor] nvarchar(100) NULL,
        [TelefonoVendedor] nvarchar(20) NULL,
        [CompradoACredito] bit NOT NULL,
        [MatriculaConOposicion] bit NOT NULL,
        [ValorOrganismoRecaudador] decimal(18,2) NULL,
        [ValorVenta] decimal(18,2) NULL,
        CONSTRAINT [PK_GarantiasVehiculo] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GarantiasVehiculo_Garantias_GarantiaId] FOREIGN KEY ([GarantiaId]) REFERENCES [Garantias] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE INDEX [IX_Garantias_GaranteId] ON [Garantias] ([GaranteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE UNIQUE INDEX [IX_GarantiasInmueble_GarantiaId] ON [GarantiasInmueble] ([GarantiaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE INDEX [IX_GarantiasInmueble_MunicipioId] ON [GarantiasInmueble] ([MunicipioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE INDEX [IX_GarantiasInmueble_ProvinciaId] ON [GarantiasInmueble] ([ProvinciaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE INDEX [IX_GarantiasVehiculo_Chasis] ON [GarantiasVehiculo] ([Chasis]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE UNIQUE INDEX [IX_GarantiasVehiculo_GarantiaId] ON [GarantiasVehiculo] ([GarantiaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    CREATE INDEX [IX_GarantiasVehiculo_Placa] ON [GarantiasVehiculo] ([Placa]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    ALTER TABLE [Garantias] ADD CONSTRAINT [FK_Garantias_Clientes_GaranteId] FOREIGN KEY ([GaranteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260819210335_Fase20_GarantiaEstructuradaVehiculoInmueble', N'10.0.10');
END;

COMMIT;
GO

