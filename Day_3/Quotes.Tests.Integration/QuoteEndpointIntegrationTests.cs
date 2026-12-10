using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuotesApi.Data;

namespace Quotes.Tests.Integration;

[Collection("SQL Server integration tests")]
public sealed class QuoteEndpointIntegrationTests
{
    private readonly SqlServerFixture _fixture;

    public QuoteEndpointIntegrationTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateQuote_ValidRequest_ReturnsCreatedQuote()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();

        var response = await app.Client.PostAsJsonAsync(
            "/api/quotes",
            new { author = "Maya Angelou", text = "Keep going." });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var quote = await response.Content.ReadFromJsonAsync<JsonElement>();
        quote.GetProperty("author").GetString().Should().Be("Maya Angelou");
        quote.GetProperty("text").GetString().Should().Be("Keep going.");
    }

    [Fact]
    public async Task CreateQuote_InvalidAuthor_ReturnsBadRequest()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();

        var response = await app.Client.PostAsJsonAsync(
            "/api/quotes",
            new { author = "   ", text = "Valid quote" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType
            .Should().Be("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("errors").TryGetProperty("Author", out _).Should().BeTrue();
    }

    [Fact]
    public async Task CreateQuote_AnonymousRequest_ReturnsUnauthorized()
    {
        using var app = IntegrationTestApplication.Start(_fixture);

        var response = await app.Client.PostAsJsonAsync(
            "/api/quotes",
            new { author = "Author", text = "Valid quote" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ListQuotes_ValidPage_ReturnsPaginatedQuotes()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        await CreateQuoteAsync(app, "First author");
        await CreateQuoteAsync(app, "Second author");

        var response = await app.Client.GetAsync("/api/quotes?page=1&size=1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var page = await response.Content.ReadFromJsonAsync<JsonElement>();
        page.GetProperty("totalCount").GetInt32().Should().Be(2);
        page.GetProperty("items").GetArrayLength().Should().Be(1);
    }

    [Fact]
    public async Task ListQuotes_InvalidPageSize_ReturnsBadRequest()
    {
        using var app = IntegrationTestApplication.Start(_fixture);

        var response = await app.Client.GetAsync("/api/quotes?page=0&size=101");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetQuote_UnknownId_ReturnsNotFound()
    {
        using var app = IntegrationTestApplication.Start(_fixture);

        var response = await app.Client.GetAsync("/api/quotes/999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateQuote_ValidRequest_ReturnsNoContentAndPersistsAuthor()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        var id = await CreateQuoteAsync(app);

        var response = await app.Client.PutAsJsonAsync(
            $"/api/quotes/{id}",
            new { author = "New Author" });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var quote = await app.Client.GetFromJsonAsync<JsonElement>($"/api/quotes/{id}");
        quote.GetProperty("author").GetString().Should().Be("New Author");
    }

    [Fact]
    public async Task UpdateQuote_AuthenticatedWithoutWriteScope_ReturnsForbidden()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        var id = await CreateQuoteAsync(app);
        app.AuthenticateAs(userId: 2, includeWriteScope: false);

        var response = await app.Client.PutAsJsonAsync(
            $"/api/quotes/{id}",
            new { author = "Denied Author" });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteQuote_OwnerRequest_ReturnsNoContent()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        var id = await CreateQuoteAsync(app);

        var response = await app.Client.DeleteAsync($"/api/quotes/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteQuote_NonOwnerRequest_ReturnsForbidden()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        var id = await CreateQuoteAsync(app);
        app.AuthenticateAs(userId: 2);

        var response = await app.Client.DeleteAsync($"/api/quotes/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteQuote_UnknownId_ReturnsNotFound()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();

        var response = await app.Client.DeleteAsync("/api/quotes/999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static async Task<int> CreateQuoteAsync(
        IntegrationTestApplication app,
        string author = "Test Author")
    {
        var response = await app.Client.PostAsJsonAsync(
            "/api/quotes",
            new { author, text = "Test quote text" });
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var quote = await response.Content.ReadFromJsonAsync<JsonElement>();
        return quote.GetProperty("id").GetInt32();
    }
}
