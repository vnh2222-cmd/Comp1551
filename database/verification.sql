-- Optional SQL Server verification queries for development and the video demonstration.
USE FestivalManagement;
GO

-- Expected after expandeddata.sql: 24 people, eight for each role.
SELECT Role, COUNT(*) AS ActiveRecordCount
FROM dbo.Persons
WHERE DeletedAtUtc IS NULL
GROUP BY Role
ORDER BY Role;

-- These records remain stored and can be restored using their original PersonID.
SELECT PersonID, Name, Email, Role, DeletedAtUtc
FROM dbo.Persons
WHERE DeletedAtUtc IS NOT NULL
ORDER BY DeletedAtUtc DESC, PersonID;

-- Expected: ten genres and ten product categories.
SELECT (SELECT COUNT(*) FROM dbo.Genres) AS GenreCount,
       (SELECT COUNT(*) FROM dbo.ProductCategories) AS CategoryCount;

SELECT p.PersonID, p.Name, p.Email, p.Role, p.DeletedAtUtc
FROM dbo.Persons AS p
ORDER BY p.PersonID;

SELECT p.Name, performer.Fee,
       STRING_AGG(g.Name, ', ') WITHIN GROUP (ORDER BY g.Name) AS Genres
FROM dbo.Persons AS p
INNER JOIN dbo.Performers AS performer ON performer.PersonID = p.PersonID
INNER JOIN dbo.PerformerGenres AS pg ON pg.PersonID = performer.PersonID
INNER JOIN dbo.Genres AS g ON g.GenreID = pg.GenreID
GROUP BY p.PersonID, p.Name, performer.Fee;

SELECT p.Name, crew.HourlyRate, crew.EmploymentType, crew.WeeklyHours
FROM dbo.Persons AS p
INNER JOIN dbo.CrewMembers AS crew ON crew.PersonID = p.PersonID;

SELECT p.Name, vendor.BusinessName,
       STRING_AGG(category.Name, ', ') WITHIN GROUP (ORDER BY category.Name) AS Categories
FROM dbo.Persons AS p
INNER JOIN dbo.Vendors AS vendor ON vendor.PersonID = p.PersonID
INNER JOIN dbo.VendorCategories AS vc ON vc.PersonID = vendor.PersonID
INNER JOIN dbo.ProductCategories AS category ON category.CategoryID = vc.CategoryID
GROUP BY p.PersonID, p.Name, vendor.BusinessName;

-- Both checks should return zero rows.
SELECT performer.PersonID, COUNT(pg.GenreID) AS GenreCount
FROM dbo.Performers AS performer
LEFT JOIN dbo.PerformerGenres AS pg ON pg.PersonID = performer.PersonID
GROUP BY performer.PersonID
HAVING COUNT(pg.GenreID) <> 2;

SELECT vendor.PersonID, COUNT(vc.CategoryID) AS CategoryCount
FROM dbo.Vendors AS vendor
LEFT JOIN dbo.VendorCategories AS vc ON vc.PersonID = vendor.PersonID
GROUP BY vendor.PersonID
HAVING COUNT(vc.CategoryID) <> 3;
GO
