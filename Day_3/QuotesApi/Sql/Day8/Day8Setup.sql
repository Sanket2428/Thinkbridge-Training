
USE QuotesApi_Dev;
GO

-- Day 8: Create an isolated table for index experiments.
-- This drops only the dedicated Day8IndexLab table if it already exists.

IF OBJECT_ID('dbo.Day8IndexLab', 'U') IS NOT NULL
    DROP TABLE dbo.Day8IndexLab;
GO

-- Create a HEAP: deliberately no primary key or indexes yet.
CREATE TABLE dbo.Day8IndexLab
(
    RowId       BIGINT        NOT NULL,
    CustomerId  INT           NOT NULL,
    Region      VARCHAR(20)   NOT NULL,
    OrderStatus VARCHAR(20)   NOT NULL,
    OrderDate   DATE          NOT NULL,
    Amount      DECIMAL(12,2) NOT NULL,
    Description VARCHAR(100)  NOT NULL
);
GO

-- Generate exactly 100,000 rows.
WITH Numbers AS
(
    SELECT TOP (100000)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects AS a
    CROSS JOIN sys.all_objects AS b
)
INSERT INTO dbo.Day8IndexLab
(
    RowId,
    CustomerId,
    Region,
    OrderStatus,
    OrderDate,
    Amount,
    Description
)
SELECT
    n,
    ((n * 37) % 10000) + 1,
    CASE n % 5
        WHEN 0 THEN 'North'
        WHEN 1 THEN 'South'
        WHEN 2 THEN 'East'
        WHEN 3 THEN 'West'
        ELSE 'Central'
    END,
    CASE n % 4
        WHEN 0 THEN 'Pending'
        WHEN 1 THEN 'Completed'
        WHEN 2 THEN 'Cancelled'
        ELSE 'Shipped'
    END,
    DATEADD(DAY, -CONVERT(INT, (n * 17) % 2000), CONVERT(DATE, GETDATE())),
    CONVERT(DECIMAL(12,2), ((n * 29) % 50000) / 100.0 + 10),
    CONCAT('Sample order number ', n)
FROM Numbers;
GO

-- Verify the generated dataset.
SELECT COUNT(*) AS TotalRows
FROM dbo.Day8IndexLab;

-- Verify that the table has no indexes.
EXEC sys.sp_helpindex 'dbo.Day8IndexLab';
GO
