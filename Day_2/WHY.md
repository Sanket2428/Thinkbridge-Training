# Why: Quote Refactor

Day 2 changed `Quote` from a data bag into a rich domain model, centralizing rules in the entity:

- `Quote.Create(author, text)` is the private-constructor factory; `Result<Quote>` returns validation errors as values.
- `Text` has no setter, and EF Core rejects persistence changes. EF uses the private constructor; `Text` is explicitly mapped.
- `Delete()` flags the quote, and a global filter hides deleted records. Ignore filters remain available for audits.
- `PUT` changes only Author through `ChangeAuthor()`; legacy `Text` JSON cannot overwrite it.
- Domain validation is authoritative; DTO attributes mirror length limits, and the database provides null safety.
- Unicode-aware validation uses `Rune`. A minimal migration adds `IsDeleted`, preserving existing quotes.
- Separate author/text value objects would add complexity without enough benefit.

For example, an anemic entity could let a `PUT` overwrite immutable Text or save 1,001 characters. The rich model prevents the overwrite and rejects the overlong quote at creation.

`Collection`, cancellation, exception handling, and `Program.cs` remain unchanged.

## Verification

- `Tests.Domain`: 48 passed
- `QuotesApi.Tests`: 42 passed
