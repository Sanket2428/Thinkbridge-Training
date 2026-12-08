# Why: Quote refactor from anemic to rich domain model

This document explains the reasoning behind the Day 2 refactor of the `Quote` entity. For the rules themselves and the open business decisions, see [`QuotesApi/README.md`](QuotesApi/README.md).

## The problem with the anemic model

The original `Quote` was a data bag:

```csharp
public sealed class Quote
{
    public int Id { get; set; }
    public required string Author { get; set; }
    public required string Text { get; set; }
}
```

Any code could create or change a quote into any state. The rules lived elsewhere, and they disagreed with each other: the request DTOs and EF config allowed 100/2000 characters while the requirement is 200/1000. `PUT` overwrote `Text`, and `DELETE` removed the row for good. Nothing in the model stopped any of that.

A rich model moves the rules into the entity, so an invalid `Quote` can't exist no matter who creates it.

## Decisions

### 1. A static factory, `Quote.Create(author, text)`

**Why:** The constructor is private, so `Create` is the only way to make a new quote. Validation can't be skipped or forgotten, whether the caller is the API, a test, a seed script or a future background job.

### 2. Return `Result<Quote>` instead of throwing

**Why:** Invalid user input is an expected outcome, not an exceptional one. A result type:
- makes failure part of the method signature, so callers have to handle it;
- avoids exception handling for normal control flow;
- carries a `DomainError(Field, Message)` that the endpoint turns directly into the same `400` validation problem the request validator produces, so clients see one consistent error shape.

`Result<T>` is about 25 lines of plain C#. A library (FluentResults, ErrorOr, OneOf) would add a dependency for something this small.

`Collection` still throws exceptions. Changing it was out of scope, and its behavior and tests are preserved.

### 3. `Text` is getter-only, plus an EF Core guard

**Why:** The requirement is that Text *never* changes after creation. It is protected at two levels:

| Level | Mechanism | Stops |
|---|---|---|
| Compile time | `public string Text { get; }`, with no setter of any kind | All domain and application code |
| Persistence | `SetAfterSaveBehavior(PropertySaveBehavior.Throw)` | Code that goes around the entity, e.g. `dbContext.Entry(q).Property(x => x.Text).CurrentValue = ...` |

A `private set` would have been weaker: methods inside `Quote` could still change it.

### 4. EF Core uses the private constructor

**Why:** The model shouldn't contain a public parameterless constructor or public setters just for the ORM. EF Core's constructor binding calls `private Quote(string author, string text)`, matching parameters to properties by name, and sets `Id` and `IsDeleted` through private setters. `Text` is mapped explicitly because EF doesn't map getter-only properties by convention. A test reads a saved quote back to prove this works.

### 5. Soft delete with `IsDeleted` and a global query filter

**Why:** Quotes must never be permanently deleted. Collections reference them by ID, and the data may matter for auditing or recovery.

- `quote.Delete()` sets the flag. It's a domain method, so callers express intent instead of setting a field.
- `HasQueryFilter(q => !q.IsDeleted)` hides deleted quotes from **every** query in one place. Get, list, update and a second delete all treat a deleted quote as not found, with no `Where` clause repeated in each repository method that could later be forgotten.
- `IgnoreQueryFilters()` is still available for deliberate admin or audit access.

### 6. `PUT` updates Author only

**Why:** With Text immutable, `PUT` can only change Author, through `quote.ChangeAuthor(author)`, which uses the same validation as `Create`. `Text` was removed from `UpdateQuoteRequest`. Because JSON ignores unknown fields, an older client that still sends `text` gets `204` and the text stays unchanged rather than the request failing. A test covers this.

### 7. Validation in the domain; DTO attributes only mirror it

**Why:** The domain is the only layer every code path goes through, so it is the source of truth.

| Layer | Role |
|---|---|
| `Quote` | All business rules; cannot be skipped |
| `[StringLength]` on DTOs | Fast feedback and OpenAPI documentation; mirrors the length limits only |
| Database | `NOT NULL` safety net (SQLite does not enforce length) |

### 8. Rules that reject only impossible content

`Quote.Create("a", "bb")` succeeds, on purpose. The domain rejects only content no real quote could have:

- no letter or digit in any script (`"..."`, a zero-width space);
- control characters (line breaks and tabs are allowed in Text);
- extra whitespace in Author is collapsed rather than rejected.

**Why not stricter?** Every obvious "meaningfulness" rule rejects real data. A 3-character minimum author rejects 老子 (Laozi) and 孔子 (Confucius). A word minimum rejects "Jesus wept." A letters-only author rejects "50 Cent" and "O'Brien". Invariants should encode rules the business has stated, not developer guesses. The undecided rules are listed as open questions in the README for the product owner.

`Rune.IsLetterOrDigit` is used instead of `char.IsLetterOrDigit` so characters outside the Basic Multilingual Plane (e.g. 𠀀) count. Invisible formatting characters are not banned outright, because the zero-width non-joiner is normal in Persian spelling.

### 9. Minimal migration

**Why:** The generated `QuoteRichModel` migration only adds `IsDeleted` (`INTEGER NOT NULL DEFAULT 0`), so every existing quote stays visible. The length changes (100→200, 2000→1000) appear only in the model snapshot: SQLite stores both as `TEXT` without a length, so no table rebuild is needed and existing data is untouched. Rows loaded from the database are not revalidated, so any existing quote longer than 1000 characters still loads.

### 10. No value objects (yet)

**Why:** `AuthorName` and `QuoteText` value objects are the textbook DDD next step. For two string fields with simple rules they would add types and EF mapping without real benefit. The rules sit in one private `Validate` method, so extracting value objects later is a contained change if the rules grow or need reuse.

## What was deliberately not changed

- **`Collection`** behavior, its exception-based errors and its tests.
- **CancellationToken** flow: every repository method still takes and passes the token, and all cancellation tests pass.
- **`ApiExceptionHandler`** and `Program.cs`: Quote errors are results, not exceptions, so they don't go through the exception handler.

## Verification

| Project | Result |
|---|---|
| `Tests.Domain` | 48 passed (6 Collection + 42 Quote) |
| `QuotesApi.Tests` | 42 passed (33 existing + 9 Quote endpoint/persistence) |
