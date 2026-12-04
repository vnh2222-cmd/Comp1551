-- Run once for an existing FestivalManagement database. Safe to rerun.
USE [FestivalManagement];
GO

-- Existing records start active because the new deletion timestamp is nullable.
IF COL_LENGTH(N'dbo.Persons', N'DeletedAtUtc') IS NULL
    ALTER TABLE dbo.Persons ADD DeletedAtUtc DATETIME2(3) NULL;
GO
