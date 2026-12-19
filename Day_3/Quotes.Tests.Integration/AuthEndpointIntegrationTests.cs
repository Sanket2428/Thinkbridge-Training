using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace Quotes.Tests.Integration;

[Collection("SQL Server integration tests")]
public sealed class AuthEndpointIntegrationTests
{
    private readonly SqlServerFixture _fixture;

    public AuthEndpointIntegrationTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsAccessAndRefreshTokens()
    {
        using var app = IntegrationTestApplication.Start(_fixture, seedUser: true);

        var response = await app.Client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = IntegrationTestApplication.SeedEmail,
                password = IntegrationTestApplication.SeedPassword
            });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tokens = await response.Content.ReadFromJsonAsync<JsonElement>();
        tokens.GetProperty("access_token").GetString().Should().NotBeNullOrWhiteSpace();
        tokens.GetProperty("refresh_token").GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        using var app = IntegrationTestApplication.Start(_fixture, seedUser: true);

        var response = await app.Client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = IntegrationTestApplication.SeedEmail,
                password = "wrong-password"
            });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_ReusedToken_RevokesReplacementTokenChain()
    {
        using var app = IntegrationTestApplication.Start(_fixture, seedUser: true);
        var login = await LoginAsync(app);

        var firstRefresh = await app.Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken = login.RefreshToken });
        firstRefresh.StatusCode.Should().Be(HttpStatusCode.OK);
        var rotated = await firstRefresh.Content.ReadFromJsonAsync<JsonElement>();
        var replacementToken = rotated.GetProperty("refresh_token").GetString();
        replacementToken.Should().NotBeNullOrWhiteSpace();

        var reuse = await app.Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken = login.RefreshToken });
        reuse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var replacementReuse = await app.Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken = replacementToken });
        replacementReuse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Logout_RevokedRefreshToken_CannotBeRefreshed()
    {
        using var app = IntegrationTestApplication.Start(_fixture, seedUser: true);
        var login = await LoginAsync(app);

        var logout = await app.Client.PostAsJsonAsync(
            "/api/auth/logout",
            new { refreshToken = login.RefreshToken });
        logout.StatusCode.Should().Be(HttpStatusCode.OK);

        var refresh = await app.Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken = login.RefreshToken });
        refresh.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateQuote_ExpiredAccessToken_ReturnsUnauthorized()
    {
        using var app = IntegrationTestApplication.Start(_fixture);
        app.Client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                IntegrationTestApplication.CreateExpiredToken());

        var response = await app.Client.PostAsJsonAsync(
            "/api/quotes",
            new { author = "Author", text = "Valid quote" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static async Task<(string AccessToken, string RefreshToken)> LoginAsync(
        IntegrationTestApplication app)
    {
        var response = await app.Client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = IntegrationTestApplication.SeedEmail,
                password = IntegrationTestApplication.SeedPassword
            });
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tokens = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (
            tokens.GetProperty("access_token").GetString()!,
            tokens.GetProperty("refresh_token").GetString()!);
    }
}
