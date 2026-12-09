using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuotesApi.Data;

namespace Quotes.Tests.Integration;

public sealed class DatabaseIntegrationTests
{
    [Fact]
    public async Task ApplicationStartup_AppliesDatabaseMigrations()
    {
        using var app = IntegrationTestApplication.Start();
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();

        appliedMigrations.Should().Contain(migration =>
            migration.Contains("AddQuoteOwnerId", StringComparison.Ordinal));
        (await dbContext.Database.GetPendingMigrationsAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task NewApplicationFactory_UsesIsolatedDatabase()
    {
        using var first = IntegrationTestApplication.Start();
        using var second = IntegrationTestApplication.Start();
        first.AuthenticateAs();
        second.AuthenticateAs();

        var createResponse = await first.Client.PostAsJsonAsync(
            "/api/quotes",
            new { author = "First App", text = "Only in the first database." });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var secondPage = await second.Client.GetFromJsonAsync<JsonElement>("/api/quotes");

        secondPage.GetProperty("totalCount").GetInt32().Should().Be(0);
    }
}
