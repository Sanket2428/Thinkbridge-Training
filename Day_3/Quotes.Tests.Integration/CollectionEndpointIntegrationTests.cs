using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace Quotes.Tests.Integration;

[Collection("SQL Server integration tests")]
public sealed class CollectionEndpointIntegrationTests
{
    private readonly SqlServerFixture _fixture;

    public CollectionEndpointIntegrationTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateCollection_ValidRequest_ReturnsCreatedCollection()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();

        var response = await app.Client.PostAsJsonAsync(
            "/api/collections",
            new { name = "My Favorites", ownerId = 1 });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var collection = await response.Content.ReadFromJsonAsync<JsonElement>();
        collection.GetProperty("name").GetString().Should().Be("My Favorites");
    }

    [Fact]
    public async Task CreateCollection_AnonymousRequest_ReturnsUnauthorized()
    {
        using var app = IntegrationTestApplication.Start(_fixture);

        var response = await app.Client.PostAsJsonAsync(
            "/api/collections",
            new { name = "My Favorites", ownerId = 1 });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AddItem_ValidRequest_UsesFakeClockAndReturnsCollection()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        var collectionId = await CreateCollectionAsync(app);

        var response = await app.Client.PostAsJsonAsync(
            $"/api/collections/{collectionId}/items",
            new { quoteId = 42 });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var collection = await response.Content.ReadFromJsonAsync<JsonElement>();
        var item = collection.GetProperty("items")[0];
        item.GetProperty("quoteId").GetInt32().Should().Be(42);
        item.GetProperty("addedAt").GetDateTime().Should().Be(app.Clock.UtcNow.UtcDateTime);
    }

    [Fact]
    public async Task AddItem_DuplicateQuote_ReturnsBadRequest()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        var collectionId = await CreateCollectionAsync(app);
        await app.Client.PostAsJsonAsync(
            $"/api/collections/{collectionId}/items",
            new { quoteId = 42 });

        var response = await app.Client.PostAsJsonAsync(
            $"/api/collections/{collectionId}/items",
            new { quoteId = 42 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task AddItem_UnknownCollection_ReturnsNotFound()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();

        var response = await app.Client.PostAsJsonAsync(
            "/api/collections/999/items",
            new { quoteId = 42 });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RemoveItem_ExistingItem_ReturnsNoContent()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.AuthenticateAs();
        var collectionId = await CreateCollectionAsync(app);
        await app.Client.PostAsJsonAsync(
            $"/api/collections/{collectionId}/items",
            new { quoteId = 42 });

        var response = await app.Client.DeleteAsync(
            $"/api/collections/{collectionId}/items/42");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private static async Task<int> CreateCollectionAsync(IntegrationTestApplication app)
    {
        var response = await app.Client.PostAsJsonAsync(
            "/api/collections",
            new { name = "My Favorites", ownerId = 1 });
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var collection = await response.Content.ReadFromJsonAsync<JsonElement>();
        return collection.GetProperty("id").GetInt32();
    }
}
