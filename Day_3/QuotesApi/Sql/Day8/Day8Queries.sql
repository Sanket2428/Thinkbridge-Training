
USE QuotesApi_Dev;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

-- Query 1: Search by CustomerId
SELECT *
FROM dbo.Day8IndexLab
WHERE CustomerId = 5000;
GO

-- Query 2: Search by Region and OrderStatus
SELECT *
FROM dbo.Day8IndexLab
WHERE Region = 'North'
  AND OrderStatus = 'Completed';
GO

-- Query 3: Search by OrderDate
SELECT *
FROM dbo.Day8IndexLab
WHERE OrderDate >= '2026-01-01'
  AND OrderDate < '2027-01-01';
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO
