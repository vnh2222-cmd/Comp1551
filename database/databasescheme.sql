-- COMP1551 Festival Management System - SQL Server / LocalDB
-- WARNING: This script deletes and recreates the FestivalManagement database.
-- Close the application first and run it only against a disposable/coursework instance.
-- Run in SQL Server Management Studio or sqlcmd; GO is a batch separator.

USE master;
GO

IF DB_ID(N'FestivalManagement') IS NOT NULL
    DROP DATABASE FestivalManagement;
GO

-- Give coursework files distinct names. This also avoids colliding with an
-- orphan FestivalManagement.mdf left by an earlier LocalDB attempt.
DECLARE @DataPath NVARCHAR(4000) = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(4000));
DECLARE @LogPath NVARCHAR(4000) = CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(4000));
DECLARE @InstanceKey NVARCHAR(128) = COALESCE(
    CAST(SERVERPROPERTY('InstanceName') AS NVARCHAR(128)), N'Default');
SET @InstanceKey = REPLACE(@InstanceKey, N'#', N'_');
IF @DataPath IS NULL OR @LogPath IS NULL
    THROW 50001, 'SQL Server did not provide default data/log paths.', 1;

IF RIGHT(@DataPath, 1) NOT IN (N'\', N'/') SET @DataPath += N'\';
IF RIGHT(@LogPath, 1) NOT IN (N'\', N'/') SET @LogPath += N'\';

DECLARE @CreateSql NVARCHAR(MAX) =
    N'CREATE DATABASE FestivalManagement ON PRIMARY ' +
    N'(NAME = N''FestivalManagement'', FILENAME = N''' +
    REPLACE(@DataPath + N'COMP1551_FestivalManagement_' + @InstanceKey + N'.mdf', N'''', N'''''') +
    N''') LOG ON (NAME = N''FestivalManagement_log'', FILENAME = N''' +
    REPLACE(@LogPath + N'COMP1551_FestivalManagement_' + @InstanceKey + N'_log.ldf', N'''', N'''''') +
    N''');';
EXEC sys.sp_executesql @CreateSql;
GO

USE FestivalManagement;
GO

CREATE TABLE dbo.Persons (
    PersonID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Telephone VARCHAR(30) NOT NULL,
    Email VARCHAR(254) NOT NULL,
    Role VARCHAR(20) NOT NULL,
    DeletedAtUtc DATETIME2(3) NULL,
    CONSTRAINT PK_Persons PRIMARY KEY (PersonID),
    CONSTRAINT UQ_Persons_Email UNIQUE (Email),
    CONSTRAINT CK_Persons_Name_NotBlank CHECK (LEN(LTRIM(RTRIM(Name))) > 0),
    CONSTRAINT CK_Persons_Telephone_NotBlank CHECK (LEN(LTRIM(RTRIM(Telephone))) > 0),
    CONSTRAINT CK_Persons_Email_NotBlank CHECK (LEN(LTRIM(RTRIM(Email))) > 0),
    CONSTRAINT CK_Persons_Role CHECK (Role IN ('Performer', 'Crew', 'Vendor'))
);
GO

CREATE INDEX IX_Persons_Role ON dbo.Persons (Role);
CREATE INDEX IX_Persons_Name ON dbo.Persons (Name);

CREATE TABLE dbo.Performers (
    PersonID INT NOT NULL,
    Fee DECIMAL(10, 2) NOT NULL,
    CONSTRAINT PK_Performers PRIMARY KEY (PersonID),
    CONSTRAINT FK_Performers_Persons FOREIGN KEY (PersonID)
        REFERENCES dbo.Persons (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Performers_Fee CHECK (Fee >= 0)
);

CREATE TABLE dbo.CrewMembers (
    PersonID INT NOT NULL,
    HourlyRate DECIMAL(8, 2) NOT NULL,
    EmploymentType VARCHAR(20) NOT NULL,
    WeeklyHours INT NOT NULL,
    CONSTRAINT PK_CrewMembers PRIMARY KEY (PersonID),
    CONSTRAINT FK_CrewMembers_Persons FOREIGN KEY (PersonID)
        REFERENCES dbo.Persons (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_CrewMembers_HourlyRate CHECK (HourlyRate >= 0),
    CONSTRAINT CK_CrewMembers_EmploymentType CHECK (EmploymentType IN ('FullTime', 'PartTime')),
    CONSTRAINT CK_CrewMembers_WeeklyHours CHECK (
        (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40)
        OR (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24)
    )
);

CREATE TABLE dbo.Vendors (
    PersonID INT NOT NULL,
    BusinessName NVARCHAR(120) NOT NULL,
    CONSTRAINT PK_Vendors PRIMARY KEY (PersonID),
    CONSTRAINT FK_Vendors_Persons FOREIGN KEY (PersonID)
        REFERENCES dbo.Persons (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Vendors_BusinessName_NotBlank
        CHECK (LEN(LTRIM(RTRIM(BusinessName))) > 0)
);

CREATE TABLE dbo.Genres (
    GenreID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_Genres PRIMARY KEY (GenreID),
    CONSTRAINT UQ_Genres_Name UNIQUE (Name),
    CONSTRAINT CK_Genres_Name_NotBlank CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);

CREATE TABLE dbo.PerformerGenres (
    PersonID INT NOT NULL,
    GenreID INT NOT NULL,
    CONSTRAINT PK_PerformerGenres PRIMARY KEY (PersonID, GenreID),
    CONSTRAINT FK_PerformerGenres_Performers FOREIGN KEY (PersonID)
        REFERENCES dbo.Performers (PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_PerformerGenres_Genres FOREIGN KEY (GenreID)
        REFERENCES dbo.Genres (GenreID)
);

CREATE INDEX IX_PerformerGenres_GenreID ON dbo.PerformerGenres (GenreID);

CREATE TABLE dbo.ProductCategories (
    CategoryID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_ProductCategories PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_ProductCategories_Name UNIQUE (Name),
    CONSTRAINT CK_ProductCategories_Name_NotBlank
        CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);

CREATE TABLE dbo.VendorCategories (
    PersonID INT NOT NULL,
    CategoryID INT NOT NULL,
    CONSTRAINT PK_VendorCategories PRIMARY KEY (PersonID, CategoryID),
    CONSTRAINT FK_VendorCategories_Vendors FOREIGN KEY (PersonID)
        REFERENCES dbo.Vendors (PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_VendorCategories_Categories FOREIGN KEY (CategoryID)
        REFERENCES dbo.ProductCategories (CategoryID)
);

CREATE INDEX IX_VendorCategories_CategoryID ON dbo.VendorCategories (CategoryID);
GO
