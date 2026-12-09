-- Script base para SQL Server caso a prova utilize banco de dados
IF DB_ID('ProvaDB') IS NULL
BEGIN
    CREATE DATABASE ProvaDB;
END
GO

USE ProvaDB;
GO

IF OBJECT_ID('dbo.Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Items (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(200) NOT NULL,
        [Description] NVARCHAR(500) NULL,
        [Value] DECIMAL(18,2) NOT NULL DEFAULT 0
    );
END
GO

-- Modelo para nova entidade (ajuste nomes/tipos conforme a prova):
-- IF OBJECT_ID('dbo.Entidades', 'U') IS NULL
-- BEGIN
--     CREATE TABLE dbo.Entidades (
--         Id INT IDENTITY(1,1) PRIMARY KEY,
--         [Name] NVARCHAR(200) NOT NULL
--     );
-- END
-- GO
