-- Crea il database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RebusTest')
BEGIN
    CREATE DATABASE RebusTest;
END
GO

USE RebusTest;
GO

-- Crea le tabelle per Rebus (se non esistono già)
-- Rebus le creerà automaticamente al primo avvio, ma puoi crearle manualmente se vuoi

PRINT 'Database RebusTest pronto per Rebus';
GO
