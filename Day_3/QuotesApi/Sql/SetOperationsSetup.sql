-- Create Tags table
CREATE TABLE IF NOT EXISTS Tags
(
    TagId INTEGER PRIMARY KEY AUTOINCREMENT,
    TagName TEXT NOT NULL,
    Category TEXT NOT NULL
        CHECK (Category IN ('classic', 'modern')),
    UNIQUE (TagName, Category)
);

-- Create QuoteTags junction table
CREATE TABLE IF NOT EXISTS QuoteTags
(
    QuoteId INTEGER NOT NULL,
    TagId INTEGER NOT NULL,

    PRIMARY KEY (QuoteId, TagId),

    FOREIGN KEY (QuoteId)
        REFERENCES Quotes(Id)
        ON DELETE CASCADE,

    FOREIGN KEY (TagId)
        REFERENCES Tags(TagId)
        ON DELETE CASCADE
);