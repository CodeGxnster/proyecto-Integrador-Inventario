IF DB_ID(N'InventarioUceDb') IS NULL
BEGIN
    PRINT 'Creando la base de datos InventarioUceDb.';
    CREATE DATABASE InventarioUceDb;
END
ELSE
BEGIN
    PRINT 'La base de datos InventarioUceDb ya existe.';
END
GO
