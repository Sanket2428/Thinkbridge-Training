using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using QuotesApi.Authorization;
using QuotesApi.Models;

namespace Quotes.Tests.Unit.Authorization;

public class CanDeleteOwnQuoteHandlerTests
{
    [Fact]
    public async Task HandleAsync_MissingSubjectClaim_DoesNotAuthorizeDeletion()
    {
        var quote = Quote.Create("Author", "Quote text", 1, DateTimeOffset.UnixEpoch).Value;
        var context = new AuthorizationHandlerContext(
            [new CanDeleteOwnQuoteRequirement()],
            new ClaimsPrincipal(new ClaimsIdentity()),
            quote);

        await new CanDeleteOwnQuoteHandler().HandleAsync(context);

        context.HasSucceeded.Should().BeFalse();
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("2", false)]
    [InlineData("not-a-user-id", false)]
    public async Task HandleAsync_SubjectClaim_AuthorizesOnlyTheOwner(
        string subject,
        bool expectedSuccess)
    {
        var quote = Quote.Create("Author", "Quote text", 1, DateTimeOffset.UnixEpoch).Value;
        var user = new ClaimsPrincipal(
            new ClaimsIdentity([new Claim("sub", subject)]));
        var context = new AuthorizationHandlerContext(
            [new CanDeleteOwnQuoteRequirement()],
            user,
            quote);

        await new CanDeleteOwnQuoteHandler().HandleAsync(context);

        context.HasSucceeded.Should().Be(expectedSuccess);
    }
}
