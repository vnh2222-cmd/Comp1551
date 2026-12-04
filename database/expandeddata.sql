-- Adds fictional demonstration records without deleting existing coursework data.
-- Run after databasescheme.sql and sampledata.sql in SSMS, or rerun safely later.
USE FestivalManagement;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.Genres (Name)
SELECT v.Name
FROM (VALUES (N'Jazz'), (N'Folk'), (N'Pop'), (N'Soul')) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Genres AS g WHERE g.Name = v.Name);

INSERT INTO dbo.ProductCategories (Name)
SELECT v.Name
FROM (VALUES (N'Art Prints'), (N'Beauty'), (N'Homeware'), (N'Vinyl Records')) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ProductCategories AS c WHERE c.Name = v.Name);

DECLARE @People TABLE (
    Name NVARCHAR(100) NOT NULL,
    Telephone VARCHAR(30) NOT NULL,
    Email VARCHAR(254) NOT NULL PRIMARY KEY,
    Role VARCHAR(20) NOT NULL
);
INSERT INTO @People (Name, Telephone, Email, Role) VALUES
    (N'Amelia Stone', '07700 900401', 'amelia.stone@example.com', 'Performer'),
    (N'Chloe Morgan', '07700 900402', 'chloe.morgan@example.com', 'Performer'),
    (N'Ethan Brooks', '07700 900403', 'ethan.brooks@example.com', 'Performer'),
    (N'Grace Turner', '07700 900404', 'grace.turner@example.com', 'Performer'),
    (N'Isaac Cooper', '07700 900405', 'isaac.cooper@example.com', 'Performer'),
    (N'Olivia Price', '07700 900406', 'olivia.price@example.com', 'Performer'),
    (N'Ben Carter', '07700 900501', 'ben.carter@example.com', 'Crew'),
    (N'Ella Foster', '07700 900502', 'ella.foster@example.com', 'Crew'),
    (N'Harry Lewis', '07700 900503', 'harry.lewis@example.com', 'Crew'),
    (N'Priya Shah', '07700 900504', 'priya.shah@example.com', 'Crew'),
    (N'Samuel Wright', '07700 900505', 'samuel.wright@example.com', 'Crew'),
    (N'Zoe Evans', '07700 900506', 'zoe.evans@example.com', 'Crew'),
    (N'Ava Mitchell', '07700 900601', 'ava.mitchell@example.com', 'Vendor'),
    (N'Caleb Jones', '07700 900602', 'caleb.jones@example.com', 'Vendor'),
    (N'Freya Clarke', '07700 900603', 'freya.clarke@example.com', 'Vendor'),
    (N'Jack Wilson', '07700 900604', 'jack.wilson@example.com', 'Vendor'),
    (N'Lily Adams', '07700 900605', 'lily.adams@example.com', 'Vendor'),
    (N'Marcus Hill', '07700 900606', 'marcus.hill@example.com', 'Vendor');

-- A matching email from another role would make subtype insertion unsafe.
IF EXISTS (
    SELECT 1 FROM @People AS source
    INNER JOIN dbo.Persons AS stored ON stored.Email = source.Email
    WHERE stored.Role <> source.Role
)
    THROW 50002, 'An expanded sample email already belongs to a different role.', 1;

INSERT INTO dbo.Persons (Name, Telephone, Email, Role)
SELECT source.Name, source.Telephone, source.Email, source.Role
FROM @People AS source
WHERE NOT EXISTS (SELECT 1 FROM dbo.Persons AS stored WHERE stored.Email = source.Email);

DECLARE @Performers TABLE (
    Email VARCHAR(254) NOT NULL PRIMARY KEY,
    Fee DECIMAL(10, 2) NOT NULL,
    GenreOne NVARCHAR(80) NOT NULL,
    GenreTwo NVARCHAR(80) NOT NULL
);
INSERT INTO @Performers (Email, Fee, GenreOne, GenreTwo) VALUES
    ('amelia.stone@example.com', 2100.00, N'Jazz', N'Soul'),
    ('chloe.morgan@example.com', 1650.00, N'Pop', N'Indie'),
    ('ethan.brooks@example.com', 1950.00, N'Rock', N'Hip Hop'),
    ('grace.turner@example.com', 2350.00, N'Electronic', N'Pop'),
    ('isaac.cooper@example.com', 1450.00, N'Folk', N'R&B'),
    ('olivia.price@example.com', 2200.00, N'House', N'Soul');

INSERT INTO dbo.Performers (PersonID, Fee)
SELECT person.PersonID, source.Fee
FROM @Performers AS source
INNER JOIN dbo.Persons AS person ON person.Email = source.Email
WHERE NOT EXISTS (SELECT 1 FROM dbo.Performers AS stored WHERE stored.PersonID = person.PersonID);

INSERT INTO dbo.PerformerGenres (PersonID, GenreID)
SELECT person.PersonID, genre.GenreID
FROM @Performers AS source
INNER JOIN dbo.Persons AS person ON person.Email = source.Email
CROSS APPLY (VALUES (source.GenreOne), (source.GenreTwo)) AS choice(Name)
INNER JOIN dbo.Genres AS genre ON genre.Name = choice.Name
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.PerformerGenres AS stored
    WHERE stored.PersonID = person.PersonID AND stored.GenreID = genre.GenreID
);

DECLARE @Crew TABLE (
    Email VARCHAR(254) NOT NULL PRIMARY KEY,
    HourlyRate DECIMAL(8, 2) NOT NULL,
    EmploymentType VARCHAR(20) NOT NULL,
    WeeklyHours INT NOT NULL
);
INSERT INTO @Crew (Email, HourlyRate, EmploymentType, WeeklyHours) VALUES
    ('ben.carter@example.com', 17.75, 'FullTime', 38),
    ('ella.foster@example.com', 16.50, 'PartTime', 18),
    ('harry.lewis@example.com', 19.25, 'FullTime', 40),
    ('priya.shah@example.com', 15.75, 'PartTime', 22),
    ('samuel.wright@example.com', 18.00, 'FullTime', 32),
    ('zoe.evans@example.com', 16.25, 'PartTime', 16);

INSERT INTO dbo.CrewMembers (PersonID, HourlyRate, EmploymentType, WeeklyHours)
SELECT person.PersonID, source.HourlyRate, source.EmploymentType, source.WeeklyHours
FROM @Crew AS source
INNER JOIN dbo.Persons AS person ON person.Email = source.Email
WHERE NOT EXISTS (SELECT 1 FROM dbo.CrewMembers AS stored WHERE stored.PersonID = person.PersonID);

DECLARE @Vendors TABLE (
    Email VARCHAR(254) NOT NULL PRIMARY KEY,
    BusinessName NVARCHAR(120) NOT NULL,
    CategoryOne NVARCHAR(80) NOT NULL,
    CategoryTwo NVARCHAR(80) NOT NULL,
    CategoryThree NVARCHAR(80) NOT NULL
);
INSERT INTO @Vendors (Email, BusinessName, CategoryOne, CategoryTwo, CategoryThree) VALUES
    ('ava.mitchell@example.com', N'Canvas Corner', N'Art Prints', N'Souvenirs', N'Homeware'),
    ('caleb.jones@example.com', N'Fresh Field Kitchen', N'Hot Food', N'Cold Drinks', N'Desserts'),
    ('freya.clarke@example.com', N'Glow Garden', N'Beauty', N'Accessories', N'Souvenirs'),
    ('jack.wilson@example.com', N'Velvet Vinyl', N'Vinyl Records', N'Art Prints', N'Accessories'),
    ('lily.adams@example.com', N'Little Festival Shop', N'Clothing', N'Homeware', N'Souvenirs'),
    ('marcus.hill@example.com', N'Sunset Drinks', N'Cold Drinks', N'Desserts', N'Hot Food');

INSERT INTO dbo.Vendors (PersonID, BusinessName)
SELECT person.PersonID, source.BusinessName
FROM @Vendors AS source
INNER JOIN dbo.Persons AS person ON person.Email = source.Email
WHERE NOT EXISTS (SELECT 1 FROM dbo.Vendors AS stored WHERE stored.PersonID = person.PersonID);

INSERT INTO dbo.VendorCategories (PersonID, CategoryID)
SELECT person.PersonID, category.CategoryID
FROM @Vendors AS source
INNER JOIN dbo.Persons AS person ON person.Email = source.Email
CROSS APPLY (VALUES (source.CategoryOne), (source.CategoryTwo), (source.CategoryThree)) AS choice(Name)
INNER JOIN dbo.ProductCategories AS category ON category.Name = choice.Name
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.VendorCategories AS stored
    WHERE stored.PersonID = person.PersonID AND stored.CategoryID = category.CategoryID
);

COMMIT TRANSACTION;
GO

-- Expected on the supplied sample database: 8 people per role and 10 rows in each lookup.
SELECT Role, COUNT(*) AS RecordCount FROM dbo.Persons GROUP BY Role ORDER BY Role;
SELECT (SELECT COUNT(*) FROM dbo.Genres) AS GenreCount,
       (SELECT COUNT(*) FROM dbo.ProductCategories) AS CategoryCount;
GO
