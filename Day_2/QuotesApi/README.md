# Quotes API - Day 2 JWT and Refresh Token Auth

The .NET 10 Quotes API supports quote CRUD and pagination under `/api/quotes`, plus collection operations under `/api/collections`.

## Requirements

- .NET 10 SDK

## Run

From the repository root:

```sh
dotnet run --project Day_2/QuotesApi/QuotesApi.csproj --launch-profile http
```

The application uses SQLite and applies EF Core migrations at startup. Its database path is configured in `appsettings.json`; OpenAPI is enabled in Development.

## Authentication (JWT)

`POST`, `PUT`, and `DELETE` quote endpoints need a bearer token. `GET` quote endpoints and all collection endpoints stay public.

### Setup

The signing key is read from `Jwt:Key` and is never stored in `appsettings.json` or code. It must be at least 32 bytes (256 bits), or the app will not start. From the repository root:

```sh
dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>" --project Day_2/QuotesApi/QuotesApi.csproj
# Development only: creates this user (password stored as a BCrypt hash) at startup
dotnet user-secrets set "SeedUser:Email" "user@example.com" --project Day_2/QuotesApi/QuotesApi.csproj
dotnet user-secrets set "SeedUser:Password" "<your development password>" --project Day_2/QuotesApi/QuotesApi.csproj
```

In other environments, set the `Jwt__Key` environment variable. Issuer, audience and the token lifetime (15 minutes) are in `appsettings.json`.

### Login

`POST /api/auth/login` with `{ "email": "...", "password": "..." }` returns:

```json
{ "access_token": "<HS256 JWT>", "refresh_token": "<random value>", "expires_in": 900 }
```

A wrong password and an unknown email both return `401`. Send the token as `Authorization: Bearer <access_token>`. Requests with a missing, invalid or expired token get `401` with a `WWW-Authenticate: Bearer ...` header.

### Refresh tokens

Refresh tokens are random, opaque values with a seven-day lifetime. The server stores only each token's SHA-256 hash in the `RefreshTokens` table, along with its user, expiry, revocation time, replacement hash, and token-family ID.

`POST /api/auth/refresh` accepts `{ "refreshToken": "<refresh_token>" }`. If the token exists, is not expired, and has not been revoked, the API issues a new access/refresh pair, revokes the submitted token, and records the replacement hash. Use the new refresh token for the next refresh; each refresh token is single-use.

If a previously rotated token is submitted again, the API treats it as reuse: it revokes all active tokens in that token family, logs a warning security event, and returns `401 Unauthorized`. Unknown, expired, and revoked tokens also return `401`.

`POST /api/auth/logout` accepts the same refresh-token request body and revokes that token if it exists and is active. It returns `200 OK` even if the token is unknown or already revoked. Logout revokes refresh-token access; an already-issued access JWT remains valid until it expires.

Refresh and logout are token-based endpoints and do not require an access-token bearer header.

Example refresh:

```bash
curl -i -X POST http://localhost:5029/api/auth/refresh \
  -H "Content-Type: application/json" \
  -d "{\"refreshToken\":\"YOUR_REFRESH_TOKEN\"}"
```

Example logout:

```bash
curl -i -X POST http://localhost:5029/api/auth/logout \
  -H "Content-Type: application/json" \
  -d "{\"refreshToken\":\"YOUR_REFRESH_TOKEN\"}"
```

### Postman checks

Import `QuotesApi.postman_collection.json`. Set its `test_email` and `test_password` variables to the Development user configured above. Create/select a Postman environment with `jwt_key` set to the same local `Jwt:Key`; do not commit or export that secret. Run the collection in order:

1. Login — saves `access_token`.
2. Create quote without a token — expects `401` and a Bearer challenge.
3. Create quote with a valid token — expects `201` and saves the quote ID.
4. Create quote with an expired token — expects `401` with `error="invalid_token"` and an expiration detail.

GET stays public. POST, PUT, and DELETE require authentication.

### Curl verification

Use the following commands after starting the API at `http://localhost:5029`.

**1. POST without an access token — expected 401 Unauthorized**

```bash
curl -i -X POST http://localhost:5029/api/quotes \
  -H "Content-Type: application/json" \
  -d "{\"author\":\"Test Author\",\"text\":\"JWT authentication test\"}"
```

Expected response: `401 Unauthorized`.

**2. POST with a valid access token — expected 201 Created**

```bash
curl -i -X POST http://localhost:5029/api/quotes \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -d "{\"author\":\"Test Author\",\"text\":\"JWT authentication test\"}"
```

Expected response: `201 Created`.

**3. POST with an expired access token — expected 401 Unauthorized**

```bash
curl -i -X POST http://localhost:5029/api/quotes \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_EXPIRED_TOKEN" \
  -d "{\"author\":\"Test Author\",\"text\":\"JWT authentication test\"}"
```

Expected response: `401 Unauthorized`, with a `WWW-Authenticate: Bearer` challenge indicating an invalid or expired token.

Replace the token placeholders with locally generated tokens. Never include real tokens or signing keys in this README.


## Tests

```sh
dotnet test Day_2/QuotesApi.Tests/QuotesApi.Tests.csproj
```

The auth tests cover login, refresh-token rotation, reuse detection, logout, and quote endpoint authorization.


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
