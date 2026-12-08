# Quotes API - Day1 Piece 2

The Day1 copy of the .NET 10 Quotes API Piece 2 sample. It provides quote CRUD and pagination routes under `/api/quotes`, and collection creation and item add/remove routes under `/api/collections`.

## Requirements

- .NET 10 SDK

## Run

From the repository root:

```sh
dotnet run --project Day1/piece2/QuotesApi/QuotesApi.csproj
```

The application uses SQLite and applies EF Core migrations at startup. Its database path is configured in `appsettings.json`; OpenAPI is enabled in Development.

## Tests

```sh
dotnet test Day1/piece2/QuotesApi.Tests/QuotesApi.Tests.csproj
```


## Quote business rules

`Quote` is a rich domain model. Every quote is created through `Quote.Create(author, text)`, and the author is changed through `quote.ChangeAuthor(author)`. Both return either the quote or a `DomainError`, which the API returns as a `400` validation problem.

Enforced in the domain (`Models/Quote.cs`):

- **Author:** 1–200 characters after trimming. Runs of whitespace are collapsed into one space. It must contain at least one letter or digit, in any script, and no control characters.
- **Text:** 1–1000 characters after trimming. It must contain at least one letter or digit and no control characters; line breaks and tabs are allowed.
- **Text is immutable** after creation: the property has no setter, and EF Core throws if it is modified after saving.
- **Soft deletion:** deleting sets `IsDeleted`. The row is kept, and deleted quotes are hidden from every normal query.

These rules reject content no real quote could have, such as `"..."` or a zero-width space. They deliberately accept short real content such as `老子` (Laozi) or `"Jesus wept."`.

### Open business decisions

The current rules accept short but syntactically valid values such as author `"a"` with text `"bb"`. Rejecting them needs a business decision, because each option also rejects some real quotes:

1. **Minimum meaningful length.** Should Text require, for example, at least 3 letters or digits? That would reject `"仁"` and similar one-character quotes. A minimum for Author would reject `"Q"` or `"孔子"`. If adopted, count letters and digits rather than raw characters, and add it in `Quote.Validate`.
2. **Unknown authors.** Should an unknown author be stored as an agreed value such as `"Anonymous"` or `"Unknown"`, or should Author become optional?
3. **Duplicates.** Should the same author and text be allowed twice? Enforcing this needs the database (a check in the endpoint or repository, or a unique index), not the `Quote` entity.
4. **Placeholder and junk content** (`"test"`, `"asdf"`, `"aaaa"`). Blocklists and repetition rules have false positives and are easy to get around. If this matters, prefer moderation (a review status or user reports) over more validation.
5. **Collections referencing deleted quotes.** A collection keeps the IDs of quotes that are later soft-deleted. Should those items be hidden, removed, or kept?
