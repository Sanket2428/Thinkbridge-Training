-- Add tags in two categories
INSERT OR IGNORE INTO Tags (TagName, Category)
VALUES
('wisdom', 'classic'),
('philosophy', 'classic'),
('literature', 'classic'),
('motivation', 'modern'),
('success', 'modern'),
('philosophy', 'modern'),
('inspiration', 'modern');

-- Assign tags to selected authors
-- Charles Dickens and Lewis Carroll intentionally remain untagged.

INSERT OR IGNORE INTO QuoteTags (QuoteId, TagId)
SELECT q.Id, t.TagId
FROM Quotes q
JOIN Tags t ON
(
    (q.Author = 'APJ Abdul Kalam'
        AND t.Category = 'modern'
        AND t.TagName IN ('motivation', 'success'))

    OR

    (q.Author = 'Albert Einstein'
        AND t.Category = 'classic'
        AND t.TagName IN ('philosophy', 'wisdom'))

    OR

    (q.Author = 'Robert Frost'
        AND t.Category IN ('classic', 'modern')
        AND (
            (t.Category = 'classic' AND t.TagName = 'philosophy')
            OR
            (t.Category = 'modern' AND t.TagName = 'inspiration')
        ))

    OR

    (q.Author = 'Rumi'
        AND (
            (t.Category = 'classic' AND t.TagName = 'wisdom')
            OR
            (t.Category = 'modern' AND t.TagName = 'inspiration')
        ))

    OR

    (q.Author = 'William Shakespeare'
        AND (
            (t.Category = 'classic' AND t.TagName = 'literature')
            OR
            (t.Category = 'modern' AND t.TagName = 'philosophy')
        ))
)
WHERE q.IsDeleted = 0;