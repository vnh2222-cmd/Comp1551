-- COMP1551 Festival Management System - SQL Server sample data
-- Run only after databasescheme.sql against the disposable FestivalManagement database.
-- Then run expandeddata.sql to add 18 more people and four lookup values per table.

USE FestivalManagement;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

SET IDENTITY_INSERT dbo.Genres ON;
INSERT INTO dbo.Genres (GenreID, Name) VALUES
    (1, N'Electronic'), (2, N'House'), (3, N'Rock'),
    (4, N'Indie'), (5, N'Hip Hop'), (6, N'R&B');
SET IDENTITY_INSERT dbo.Genres OFF;

SET IDENTITY_INSERT dbo.ProductCategories ON;
INSERT INTO dbo.ProductCategories (CategoryID, Name) VALUES
    (1, N'Hot Food'), (2, N'Cold Drinks'), (3, N'Desserts'),
    (4, N'Clothing'), (5, N'Accessories'), (6, N'Souvenirs');
SET IDENTITY_INSERT dbo.ProductCategories OFF;

SET IDENTITY_INSERT dbo.Persons ON;
INSERT INTO dbo.Persons (PersonID, Name, Telephone, Email, Role) VALUES
    (1, N'Maya Collins', '07700 900101', 'maya.collins@example.com', 'Performer'),
    (2, N'Leo Grant', '07700 900102', 'leo.grant@example.com', 'Performer'),
    (3, N'Aisha Patel', '07700 900201', 'aisha.patel@example.com', 'Crew'),
    (4, N'Daniel Reed', '07700 900202', 'daniel.reed@example.com', 'Crew'),
    (5, N'Sofia Bennett', '07700 900301', 'sofia.bennett@example.com', 'Vendor'),
    (6, N'Noah Hughes', '07700 900302', 'noah.hughes@example.com', 'Vendor');
SET IDENTITY_INSERT dbo.Persons OFF;

INSERT INTO dbo.Performers (PersonID, Fee) VALUES (1, 2500.00), (2, 1800.00);
-- Each sample performer has exactly two genres.
INSERT INTO dbo.PerformerGenres (PersonID, GenreID) VALUES
    (1, 1), (1, 2), (2, 3), (2, 4);

INSERT INTO dbo.CrewMembers (PersonID, HourlyRate, EmploymentType, WeeklyHours) VALUES
    (3, 18.50, 'FullTime', 35),
    (4, 14.25, 'PartTime', 20);

INSERT INTO dbo.Vendors (PersonID, BusinessName) VALUES
    (5, N'Festival Bites'),
    (6, N'Soundwave Merch');
-- Each sample vendor has exactly three product categories.
INSERT INTO dbo.VendorCategories (PersonID, CategoryID) VALUES
    (5, 1), (5, 2), (5, 3),
    (6, 4), (6, 5), (6, 6);

COMMIT TRANSACTION;
GO
