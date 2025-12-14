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
GO

CREATE TABLE [Calificaciones] (
    [Id] int NOT NULL IDENTITY,
    [IdColegio] int NOT NULL,
    [IdMateria] int NOT NULL,
    [IdUsuario] int NOT NULL,
    [Valor] decimal(5,2) NOT NULL,
    CONSTRAINT [PK_Calificaciones] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Colegios] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(256) NOT NULL,
    [TipoColegio] nvarchar(64) NOT NULL,
    CONSTRAINT [PK_Colegios] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Materias] (
    [Id] int NOT NULL IDENTITY,
    [IdColegio] int NOT NULL,
    [Nombre] nvarchar(256) NOT NULL,
    [Area] nvarchar(128) NOT NULL,
    [NumeroEstudiantes] int NOT NULL,
    [DocenteAsignado] nvarchar(512) NOT NULL,
    [Curso] nvarchar(64) NOT NULL,
    [Paralelo] nvarchar(16) NOT NULL,
    CONSTRAINT [PK_Materias] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Usuarios] (
    [Id] int NOT NULL IDENTITY,
    [NombreCompleto] nvarchar(256) NOT NULL,
    [Username] nvarchar(128) NOT NULL,
    [Password] nvarchar(128) NOT NULL,
    [CorreoElectronico] nvarchar(256) NOT NULL,
    [Rol] nvarchar(32) NOT NULL,
    CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
);
GO

CREATE UNIQUE INDEX [IX_Colegios_Nombre] ON [Colegios] ([Nombre]);
GO

CREATE UNIQUE INDEX [IX_Materias_Nombre] ON [Materias] ([Nombre]);
GO

CREATE UNIQUE INDEX [IX_Usuarios_Username] ON [Usuarios] ([Username]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213215203_InitialMigration', N'8.0.0');
GO

COMMIT;
GO


