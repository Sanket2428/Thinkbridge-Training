USE QuotesApi_Dev;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

-- AFTER: Covering index eliminates the Key Lookup.
SELECT
    CustomerId,
    Description,
    Amount
FROM dbo.Day8CoveringLab
WHERE CustomerId = 5000
OPTION (RECOMPILE);
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO
