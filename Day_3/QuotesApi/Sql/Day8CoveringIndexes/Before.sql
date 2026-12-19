USE QuotesApi_Dev;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

-- BEFORE: Non-covering index.
-- Description and Amount are not stored in the non-clustered index.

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
