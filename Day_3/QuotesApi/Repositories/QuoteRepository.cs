using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;
using QuotesApi.Models;
using System.Diagnostics;
using QuotesApi.Abstractions;

namespace QuotesApi.Repositories;

public sealed class QuoteRepository(
    ApplicationDbContext dbContext,
    ILogger<QuoteRepository> logger,
    IClock clock) : IQuoteRepository
{

    public async Task<(IReadOnlyList<Quote> Items, int TotalCount)> GetPageAsync(
        int page, int size, CancellationToken cancellationToken)
    {
        using var activity =
            ActivitySource.StartActivity("quotes.fetch-page");

        activity?.SetTag("quotes.page", page);
        activity?.SetTag("quotes.page_size", size);

        var query = dbContext.Quotes
            .AsNoTracking()
            .OrderBy(quote => quote.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        activity?.SetTag("quotes.total_count", totalCount);
        activity?.SetTag("quotes.returned_count", items.Count);

        return (items, totalCount);
    }


    private static readonly ActivitySource ActivitySource =
    new("QuotesApi");

    public async Task<Quote?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        await dbContext.Quotes.AsNoTracking()
            .FirstOrDefaultAsync(quote => quote.Id == id, cancellationToken);

    public async Task<Quote> CreateAsync(Quote quote, CancellationToken cancellationToken)
    {
        dbContext.Quotes.Add(quote);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Created quote {QuoteId} by {Author}", quote.Id, quote.Author);
        return quote;
    }

    // Soft delete: the row is kept and flagged. The query filter hides
    // already-deleted quotes, so deleting twice returns false.
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var quote = await dbContext.Quotes.FirstOrDefaultAsync(
            item => item.Id == id, cancellationToken);
        if (quote is null)
        {
            return false;
        }

        quote.Delete(clock.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Soft-deleted quote {QuoteId}", id);
        return true;
    }

    public async Task<Result<Quote>?> UpdateAuthorAsync(
        int id,
        string author,
        CancellationToken cancellationToken)
    {
        var quote = await dbContext.Quotes.FirstOrDefaultAsync(
            item => item.Id == id,
            cancellationToken);

        if (quote is null)
        {
            return null;
        }

        if(quote.IsDeleted)
        {
            return Result<Quote>.Failure(
                new DomainError(nameof(Quote.IsDeleted), "Cannot update a deleted quote."));
        }

        // var result = quote.ChangeAuthor(author);
        var result = quote.ChangeAuthor(author, clock.UtcNow);
        if (!result.IsSuccess)
        {
            return result;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated quote {QuoteId}", id);

        return result;
    }
}