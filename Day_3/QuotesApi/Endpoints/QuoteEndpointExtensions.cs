
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using QuotesApi.Contracts;
using QuotesApi.Models;
using QuotesApi.Repositories;
using System.Diagnostics;
using Microsoft.Identity.Client.Extensions.Msal;
using QuotesApi.Abstractions;

namespace QuotesApi.Endpoints;

public static class QuoteEndpointExtensions
{
    private static readonly ActivitySource ActivitySource =
    new("QuotesApi");

    public static WebApplication MapQuoteEndpoints(this WebApplication app)
    {
        var quotes = app.MapGroup("/api/quotes").WithTags("Quotes");

        quotes.MapGet("", async Task<Results<Ok<QuotePageResponse>, ValidationProblem>> (
            int? page,
            int? size,
            IQuoteRepository repository,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("QuotesApi.QuoteEndpoints");
            var currentPage = page ?? 1;
            var pageSize = size ?? 20;

            logger.LogInformation(
                "Fetching quotes page {Page} with size {PageSize}",
                currentPage, pageSize);

            var errors = new Dictionary<string, string[]>();

            if (currentPage < 1)
                errors["page"] = ["Page must be greater than zero."];

            if (pageSize is < 1 or > 100)
                errors["size"] = ["Size must be between 1 and 100."];

            if (errors.Count > 0)
            {
                logger.LogWarning("Invalid quote pagination parameters");
                return TypedResults.ValidationProblem(errors);
            }

            using var activity = ActivitySource.StartActivity("quotes.fetch-page");

            activity?.SetTag("quotes.page", currentPage);
            activity?.SetTag("quotes.page_size", pageSize);

            var result = await repository.GetPageAsync(
                currentPage, pageSize, cancellationToken);

            activity?.SetTag("quotes.total_count", result.TotalCount);
            activity?.SetTag("quotes.returned_count", result.Items.Count());

            var response = new QuotePageResponse(
                result.Items.Select(ToResponse).ToArray(),
                currentPage, pageSize, result.TotalCount);

            logger.LogInformation(
                "Retrieved {QuoteCount} quotes from {TotalCount} total quotes",
                result.Items.Count(), result.TotalCount);

            return TypedResults.Ok(response);
        })
        .WithName("GetQuotes")
        .WithSummary("Get a page of quotes")
        .Produces<QuotePageResponse>();

        quotes.MapPut("/{id:int}",
            async Task<Results<NoContent, NotFound, ValidationProblem>> (
                int id,
                UpdateQuoteRequest request,
                IQuoteRepository repository,
                ILoggerFactory loggerFactory,
                CancellationToken cancellationToken) =>
            {
                var logger = loggerFactory.CreateLogger("QuotesApi.QuoteEndpoints");

                logger.LogInformation("Updating quote {QuoteId}", id);

                var result = await repository.UpdateAuthorAsync(
                    id, request.Author, cancellationToken);

                if (result is null)
                {
                    logger.LogWarning("Quote {QuoteId} was not found for update", id);
                    return TypedResults.NotFound();
                }

                if (!result.IsSuccess)
                {
                    logger.LogWarning(
                        "Quote {QuoteId} update validation failed: {Error}",
                        id, result.Error);

                    return ToValidationProblem(result.Error!);
                }

                logger.LogInformation("Quote {QuoteId} updated successfully", id);
                return TypedResults.NoContent();
            })
        .WithName("UpdateQuote")
        .WithSummary("Update a quote's author by ID (Text cannot be changed)")
        .RequireAuthorization("can-edit-quotes");

        quotes.MapPost("", async (
            CreateQuoteRequest request,
            ClaimsPrincipal user,
            IQuoteRepository repository,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken,
            IClock clock) =>
        {
            var logger = loggerFactory.CreateLogger("QuotesApi.QuoteEndpoints");
            var ownerIdValue = user.FindFirst("sub")?.Value;

            if (!int.TryParse(ownerIdValue, out var ownerId) || ownerId <= 0)
            {
                logger.LogWarning("Quote creation denied because subject claim is missing or invalid");
                return Results.Forbid();
            }

            logger.LogInformation(
                "Creating quote for user {UserId}", ownerId);

            var result = Quote.Create(request.Author, request.Text, ownerId, clock.UtcNow);

            if (!result.IsSuccess)
            {
                logger.LogWarning(
                    "Quote creation validation failed for user {UserId}: {Error}",
                    ownerId, result.Error);

                return ToValidationProblem(result.Error!);
            }

            var quote = await repository.CreateAsync(result.Value, cancellationToken);

            logger.LogInformation(
                "Created quote {QuoteId} for user {UserId}",
                quote.Id, ownerId);

            var response = ToResponse(quote);
            return Results.Created($"/api/quotes/{quote.Id}", response);
        })
        .WithName("CreateQuote")
        .WithSummary("Create a quote")
        .ProducesValidationProblem()
        .RequireAuthorization("can-edit-quotes");

        quotes.MapGet("/{id:int}", async Task<Results<Ok<QuoteResponse>, NotFound>> (
            int id,
            IQuoteRepository repository,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("QuotesApi.QuoteEndpoints");

            logger.LogInformation("Fetching quote {QuoteId}", id);

            var quote = await repository.GetByIdAsync(id, cancellationToken);

            if (quote is null)
            {
                logger.LogWarning("Quote {QuoteId} not found", id);
                return TypedResults.NotFound();
            }

            logger.LogInformation("Retrieved quote {QuoteId}", id);
            return TypedResults.Ok(ToResponse(quote));
        })
        .WithName("GetQuoteById")
        .WithSummary("Get a quote by ID");

        quotes.MapDelete("/{id:int}", async (
            int id,
            IQuoteRepository repository,
            IAuthorizationService authorizationService,
            ClaimsPrincipal user,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("QuotesApi.QuoteEndpoints");

            logger.LogInformation("Attempting to delete quote {QuoteId}", id);

            var quote = await repository.GetByIdAsync(id, cancellationToken);

            if (quote is null)
            {
                logger.LogWarning("Quote {QuoteId} not found for deletion", id);
                return Results.NotFound();
            }

            var authorizationResult = await authorizationService.AuthorizeAsync(
                user, quote, "can-delete-own-quote");

            if (!authorizationResult.Succeeded)
            {
                logger.LogWarning(
                    "User {UserId} is not authorized to delete quote {QuoteId}",
                    user.FindFirst("sub")?.Value ?? "unknown", id);

                return Results.Forbid();
            }

            var deleted = await repository.DeleteAsync(id, cancellationToken);

            if (!deleted)
            {
                logger.LogWarning("Quote {QuoteId} could not be deleted", id);
                return Results.NotFound();
            }

            logger.LogInformation("Quote {QuoteId} deleted successfully", id);
            return Results.NoContent();
        })
        .WithName("DeleteQuote")
        .WithSummary("Soft-delete your own quote")
        .RequireAuthorization("can-edit-quotes");

        return app;
    }

    private static QuoteResponse ToResponse(Quote quote) =>
        new(quote.Id, quote.Author, quote.Text);

    private static ValidationProblem ToValidationProblem(DomainError error) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]>
        {
            [error.Field] = [error.Message]
        });
}
