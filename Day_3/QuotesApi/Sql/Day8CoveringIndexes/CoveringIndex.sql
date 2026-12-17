USE QuotesApi_Dev;
GO

-- Covering index: includes all columns required by the query.
CREATE NONCLUSTERED INDEX IX_Day8CoveringLab_CustomerId_Covering
ON dbo.Day8CoveringLab (CustomerId)
INCLUDE (Description, Amount);
GO

-- Verify indexes.
EXEC sys.sp_helpindex 'dbo.Day8CoveringLab';
GO
