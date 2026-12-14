-- 1. Authors with quotes but no tags

SELECT Author
FROM Quotes
WHERE IsDeleted = 0

EXCEPT

SELECT DISTINCT q.Author
FROM Quotes q
INNER JOIN QuoteTags qt ON q.Id = qt.QuoteId
WHERE q.IsDeleted = 0;



SELECT DISTINCT q.Author
FROM Quotes q
INNER JOIN QuoteTags qt ON q.Id = qt.QuoteId
INNER JOIN Tags t ON t.TagId = qt.TagId
WHERE q.IsDeleted = 0
  AND t.Category = 'classic'

INTERSECT

SELECT DISTINCT q.Author
FROM Quotes q
INNER JOIN QuoteTags qt ON q.Id = qt.QuoteId
INNER JOIN Tags t ON t.TagId = qt.TagId
WHERE q.IsDeleted = 0
  AND t.Category = 'modern';


SELECT TagName
FROM Tags
WHERE Category = 'classic'

UNION

SELECT TagName
FROM Tags
WHERE Category = 'modern';