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
