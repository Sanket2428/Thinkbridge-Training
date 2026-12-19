using System.IdentityModel.Tokens.Jwt;
using System.Text;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using QuotesApi.Infrastructure;

namespace Quotes.Tests.Unit.Infrastructure;

public class AuthenticationExtensionsTests
{
    private const string TenantId = "test-tenant";
    private const string Authority =
        "https://login.microsoftonline.com/test-tenant/v2.0";

    [Fact]
    public void AddJwtAuthentication_MissingTenantId_FailsFast()
    {
        var builder = CreateBuilder(tenantId: null, audience: "test-audience");

        var exception = Assert.Throws<InvalidOperationException>(
            () => builder.AddJwtAuthentication());

        exception.Message.Should().Be("Entra:TenantId is missing.");
    }

    [Fact]
    public void AddJwtAuthentication_MissingAudience_FailsFast()
    {
        var builder = CreateBuilder(tenantId: TenantId, audience: null);

        var exception = Assert.Throws<InvalidOperationException>(
            () => builder.AddJwtAuthentication());

        exception.Message.Should().Be("Entra:Audience is missing.");
    }

    [Fact]
    public void SmartScheme_EntraIssuer_ForwardsToEntraValidation()
    {
        SelectScheme(Authority).Should().Be("Entra");
    }

    [Fact]
    public void SmartScheme_InternalIssuer_ForwardsToInternalValidation()
    {
        SelectScheme("QuotesApi").Should().Be("Bearer");
    }

    private static string SelectScheme(string issuer)
    {
        var builder = CreateBuilder(TenantId, "test-audience");
        builder.AddJwtAuthentication();

        using var app = builder.Build();
        var selector = app.Services
            .GetRequiredService<IOptionsMonitor<PolicySchemeOptions>>()
            .Get("Smart")
            .ForwardDefaultSelector;
        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("test-signing-key-with-at-least-256-bits"));
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: "test-audience",
            signingCredentials: new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256));
        var context = new DefaultHttpContext();
        context.Request.Headers.Authorization =
            $"Bearer {new JwtSecurityTokenHandler().WriteToken(token)}";

        selector.Should().NotBeNull();
        return selector!(context)
            ?? throw new InvalidOperationException("The selector did not choose a scheme.");
    }

    private static WebApplicationBuilder CreateBuilder(
        string? tenantId,
        string? audience)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["Entra:TenantId"] = tenantId,
                ["Entra:Audience"] = audience
            });
        return builder;
    }
}
