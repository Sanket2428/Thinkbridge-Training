USE QuotesApi_Dev;
GO

-- 1. Clustered index for CustomerId searches.
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Day8IndexLab_CustomerId'
      AND object_id = OBJECT_ID('dbo.Day8IndexLab')
)
BEGIN
    CREATE CLUSTERED INDEX IX_Day8IndexLab_CustomerId
    ON dbo.Day8IndexLab (CustomerId);
END;
GO

-- 2. Non-clustered composite index for Region + OrderStatus.
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Day8IndexLab_Region_Status'
      AND object_id = OBJECT_ID('dbo.Day8IndexLab')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Day8IndexLab_Region_Status
    ON dbo.Day8IndexLab (Region, OrderStatus)
    INCLUDE (RowId, OrderDate, Amount, Description);
END;
GO

-- 3. Non-clustered index for OrderDate range searches.
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Day8IndexLab_OrderDate'
      AND object_id = OBJECT_ID('dbo.Day8IndexLab')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Day8IndexLab_OrderDate
    ON dbo.Day8IndexLab (OrderDate)
    INCLUDE (RowId, Region, OrderStatus, Amount, Description);
END;
GO

-- Verify all three indexes.
EXEC sys.sp_helpindex 'dbo.Day8IndexLab';
GO
