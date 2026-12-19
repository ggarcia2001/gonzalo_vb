/*
    Script de creacion de la base de datos ReclamosDB (SQL Server 2022 / Express).
    Es idempotente: se puede ejecutar varias veces sin errores ni datos duplicados.

    Ejecucion (el archivo esta guardado en UTF-8 con BOM, por eso -f 65001):
        sqlcmd -S "localhost\SQLEXPRESS" -E -C -f 65001 -i "Scripts\ReclamosDB.sql"
*/

IF DB_ID(N'ReclamosDB') IS NULL
BEGIN
    CREATE DATABASE ReclamosDB;
END
GO

USE ReclamosDB;
GO

/* ---------- Tablas ---------- */

IF OBJECT_ID(N'dbo.CategoriasReclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CategoriasReclamos
    (
        CategoriaID INT IDENTITY(1,1) NOT NULL,
        Nombre      NVARCHAR(100)     NOT NULL,
        Descripcion NVARCHAR(100)     NOT NULL,
        Estado      BIT               NOT NULL CONSTRAINT DF_CategoriasReclamos_Estado DEFAULT (1),
        CONSTRAINT PK_CategoriasReclamos PRIMARY KEY (CategoriaID)
    );
END
GO

IF OBJECT_ID(N'dbo.EstadosReclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EstadosReclamos
    (
        EstadoID    INT IDENTITY(1,1) NOT NULL,
        Descripcion NVARCHAR(100)     NOT NULL,
        CONSTRAINT PK_EstadosReclamos PRIMARY KEY (EstadoID)
    );
END
GO

IF OBJECT_ID(N'dbo.Reclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reclamos
    (
        ReclamoID         INT IDENTITY(1,1) NOT NULL,
        NumeroReclamo     NVARCHAR(30)      NOT NULL,
        NombreSolicitante NVARCHAR(150)     NOT NULL,
        Documento         NVARCHAR(30)      NOT NULL,
        Asunto            NVARCHAR(150)     NOT NULL,
        CategoriaID       INT               NOT NULL,
        Descripcion       NVARCHAR(MAX)     NOT NULL,
        EstadoID          INT               NOT NULL,
        FechaRegistro     DATETIME          NOT NULL,
        CONSTRAINT PK_Reclamos PRIMARY KEY (ReclamoID),
        CONSTRAINT UQ_Reclamos_NumeroReclamo UNIQUE (NumeroReclamo),
        CONSTRAINT FK_Reclamos_CategoriasReclamos FOREIGN KEY (CategoriaID)
            REFERENCES dbo.CategoriasReclamos (CategoriaID) ON DELETE NO ACTION,
        CONSTRAINT FK_Reclamos_EstadosReclamos FOREIGN KEY (EstadoID)
            REFERENCES dbo.EstadosReclamos (EstadoID) ON DELETE NO ACTION
    );
END
GO

/* ---------- Datos iniciales ---------- */

-- Categorias: 4 activas y 1 inactiva (para probar la regla de categorias inactivas)
INSERT INTO dbo.CategoriasReclamos (Nombre, Descripcion, Estado)
SELECT v.Nombre, v.Descripcion, v.Estado
FROM (VALUES
    (N'Atención al cliente',   N'Reclamos por el trato o la atención recibida',          CAST(1 AS BIT)),
    (N'Facturación',           N'Reclamos por cobros, importes o comprobantes erróneos',  CAST(1 AS BIT)),
    (N'Soporte técnico',       N'Reclamos por fallas o problemas técnicos del servicio',  CAST(1 AS BIT)),
    (N'Servicio de entrega',   N'Reclamos por demoras o daños en la entrega',             CAST(1 AS BIT)),
    (N'Reclamos archivados',   N'Categoría en desuso, ya no admite nuevos reclamos',      CAST(0 AS BIT))
) AS v (Nombre, Descripcion, Estado)
WHERE NOT EXISTS (SELECT 1 FROM dbo.CategoriasReclamos c WHERE c.Nombre = v.Nombre);
GO

-- Estados: unico estado inicial
INSERT INTO dbo.EstadosReclamos (Descripcion)
SELECT v.Descripcion
FROM (VALUES
    (N'Pendiente')
) AS v (Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.EstadosReclamos e WHERE e.Descripcion = v.Descripcion);
GO
