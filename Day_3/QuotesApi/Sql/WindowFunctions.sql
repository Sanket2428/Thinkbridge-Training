WITH QuoteHistory AS
(
    SELECT
        Id,
        Author,
        Text,
        CreatedAt,

        -- Unique sequence number for each author's quotes
        ROW_NUMBER() OVER
        (
            PARTITION BY Author
            ORDER BY CreatedAt, Id
        ) AS RowNumber,

        -- Rank quotes by creation date
        RANK() OVER
        (
            PARTITION BY Author
            ORDER BY CreatedAt
        ) AS QuoteRank,

        -- Previous quote date for the same author
        LAG(CreatedAt) OVER
        (
            PARTITION BY Author
            ORDER BY CreatedAt, Id
        ) AS PreviousQuoteDate,

        -- Next quote date for the same author
        LEAD(CreatedAt) OVER
        (
            PARTITION BY Author
            ORDER BY CreatedAt, Id
        ) AS NextQuoteDate,

        -- Running count of quotes for each author
        SUM(1) OVER
        (
            PARTITION BY Author
            ORDER BY CreatedAt, Id
            ROWS BETWEEN UNBOUNDED PRECEDING
            AND CURRENT ROW
        ) AS RunningCount

    FROM Quotes
    WHERE IsDeleted = 0
)

SELECT
    Id,
    Author,
    Text,
    CreatedAt,
    RowNumber,
    QuoteRank,
    PreviousQuoteDate,
    NextQuoteDate,
    RunningCount,

    -- Difference between current and previous quote dates
    CASE
        WHEN PreviousQuoteDate IS NULL THEN NULL
        ELSE ROUND(
            julianday(CreatedAt) - julianday(PreviousQuoteDate),
            2
        )
    END AS GapDays

FROM QuoteHistory
ORDER BY Author, CreatedAt, Id;