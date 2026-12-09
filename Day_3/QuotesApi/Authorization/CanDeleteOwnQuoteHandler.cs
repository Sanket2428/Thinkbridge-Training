using Microsoft.AspNetCore.Authorization;
using QuotesApi.Models;

namespace QuotesApi.Authorization;

public sealed class CanDeleteOwnQuoteHandler
    : AuthorizationHandler<CanDeleteOwnQuoteRequirement, Quote>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanDeleteOwnQuoteRequirement requirement,
        Quote resource)
    {
        var userIdValue = context.User.FindFirst("sub")?.Value;

        if (int.TryParse(userIdValue, out var userId) &&
            userId == resource.OwnerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}