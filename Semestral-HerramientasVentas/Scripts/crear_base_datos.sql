/* =====================================================
   Base de datos: HerramientasDB   (SQL Server)
   Tabla + Procedimientos almacenados (CRUD)
   Ejecutar completo en SSMS o en Visual Studio.
   Se puede ejecutar varias veces sin error.
   ===================================================== */
IF DB_ID('HerramientasDB') IS NULL
    CREATE DATABASE HerramientasDB;
GO

USE HerramientasDB;
GO

/* ---------------- TABLA ---------------- */
IF OBJECT_ID('dbo.Herramientas', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Herramientas
    (
        Id     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Herramientas PRIMARY KEY,
        Nombre NVARCHAR(50)  NOT NULL,
        Marca  NVARCHAR(50)  NOT NULL,
        Tipo   NVARCHAR(50)  NOT NULL,
        Precio DECIMAL(10,2) NOT NULL CONSTRAINT CK_Herramientas_Precio CHECK (Precio > 0),
        CONSTRAINT UQ_Herramientas UNIQUE (Nombre, Marca, Tipo)   -- evita duplicados
    );
END
GO

/* ---------------- PROCEDIMIENTOS ALMACENADOS ---------------- */

-- GET: listar todas
CREATE OR ALTER PROCEDURE dbo.sp_Herramientas_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Marca, Tipo, Precio
    FROM dbo.Herramientas
    ORDER BY Nombre, Marca, Precio;
END
GO

-- GET: una por Id
CREATE OR ALTER PROCEDURE dbo.sp_Herramientas_ObtenerPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Marca, Tipo, Precio
    FROM dbo.Herramientas
    WHERE Id = @Id;
END
GO

-- POST: insertar (devuelve el Id nuevo)
CREATE OR ALTER PROCEDURE dbo.sp_Herramientas_Insertar
    @Nombre NVARCHAR(50),
    @Marca  NVARCHAR(50),
    @Tipo   NVARCHAR(50),
    @Precio DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Herramientas (Nombre, Marca, Tipo, Precio)
    VALUES (@Nombre, @Marca, @Tipo, @Precio);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

-- PUT: actualizar (devuelve cuántas filas cambió: 0 = no existe)
CREATE OR ALTER PROCEDURE dbo.sp_Herramientas_Actualizar
    @Id     INT,
    @Nombre NVARCHAR(50),
    @Marca  NVARCHAR(50),
    @Tipo   NVARCHAR(50),
    @Precio DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Herramientas
    SET Nombre = @Nombre, Marca = @Marca, Tipo = @Tipo, Precio = @Precio
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS Filas;
END
GO

-- DELETE: eliminar (devuelve cuántas filas borró: 0 = no existe)
CREATE OR ALTER PROCEDURE dbo.sp_Herramientas_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Herramientas WHERE Id = @Id;

    SELECT @@ROWCOUNT AS Filas;
END
GO

/* ---------------- DATOS DE EJEMPLO ---------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Herramientas)
BEGIN
    EXEC dbo.sp_Herramientas_Insertar N'Martillo',       N'Stanley', N'Carpintero',   15.50;
    EXEC dbo.sp_Herramientas_Insertar N'Martillo',       N'Stanley', N'Demolición',   28.00;
    EXEC dbo.sp_Herramientas_Insertar N'Martillo',       N'Truper',  N'Carpintero',    9.75;
    EXEC dbo.sp_Herramientas_Insertar N'Martillo',       N'Truper',  N'Goma',          8.25;
    EXEC dbo.sp_Herramientas_Insertar N'Destornillador', N'Stanley', N'Plano',         4.50;
    EXEC dbo.sp_Herramientas_Insertar N'Destornillador', N'Stanley', N'Estrella',      4.75;
    EXEC dbo.sp_Herramientas_Insertar N'Destornillador', N'Bosch',   N'Eléctrico',    39.99;
    EXEC dbo.sp_Herramientas_Insertar N'Taladro',        N'Bosch',   N'Inalámbrico', 129.00;
    EXEC dbo.sp_Herramientas_Insertar N'Taladro',        N'Bosch',   N'Percutor',     99.90;
    EXEC dbo.sp_Herramientas_Insertar N'Taladro',        N'DeWalt',  N'Inalámbrico', 159.00;
    EXEC dbo.sp_Herramientas_Insertar N'Sierra',         N'DeWalt',  N'Circular',    119.00;
    EXEC dbo.sp_Herramientas_Insertar N'Sierra',         N'Truper',  N'Manual',       12.00;
END
GO

-- Verificación
EXEC dbo.sp_Herramientas_Listar;
GO
