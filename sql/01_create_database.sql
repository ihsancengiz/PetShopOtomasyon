SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
/*
  01_create_database.sql
  PetShopDB veritabanını idempotent olarak oluşturur.
*/
IF DB_ID(N'PetShopDB') IS NULL
BEGIN
    CREATE DATABASE PetShopDB;
    PRINT 'PetShopDB olusturuldu.';
END
ELSE
BEGIN
    PRINT 'PetShopDB zaten mevcut.';
END
GO

ALTER DATABASE PetShopDB SET RECOVERY SIMPLE;
ALTER DATABASE PetShopDB SET RECURSIVE_TRIGGERS OFF;
GO

USE PetShopDB;
GO
PRINT 'PetShopDB baglami secildi. RECURSIVE_TRIGGERS OFF.';
GO

