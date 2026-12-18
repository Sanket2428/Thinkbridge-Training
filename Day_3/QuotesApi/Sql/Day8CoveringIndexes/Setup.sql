USE QuotesApi_Dev;
GO

-- Day 8: Covering Index experiment.
-- Reset only the dedicated experiment table.

DROP TABLE IF EXISTS dbo.Day8CoveringLab;
GO

-- Clustered primary key.
CREATE TABLE dbo.Day8CoveringLab
(
    RowId BIGINT NOT NULL,
    CustomerId INT NOT NULL,
    Description VARCHAR(100) NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    OrderDate DATE NOT NULL,

    CONSTRAINT PK_Day8CoveringLab
        PRIMARY KEY CLUSTERED (RowId)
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
INSERT INTO dbo.Day8CoveringLab
(
    RowId,
    CustomerId,
    Description,
    Amount,
    OrderDate
)
SELECT
    n,
    ((n * 37) % 10000) + 1,
    CONCAT('Sample order number ', n),
    CONVERT(DECIMAL(12,2), ((n * 29) % 50000) / 100.0 + 10),
    DATEADD(DAY, -CONVERT(INT, (n * 17) % 2000), CONVERT(DATE, GETDATE()))
FROM Numbers;
GO

-- Create the initial non-covering index.
CREATE NONCLUSTERED INDEX IX_Day8CoveringLab_CustomerId
ON dbo.Day8CoveringLab (CustomerId);
GO

-- Verify row count and indexes.
SELECT COUNT(*) AS TotalRows
FROM dbo.Day8CoveringLab;

EXEC sys.sp_helpindex 'dbo.Day8CoveringLab';
GO
