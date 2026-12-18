
using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;

namespace QuotesApi.Repositories;

public sealed class PerformanceRepository(
    ApplicationDbContext dbContext) : IPerformanceRepository
{
    public async Task<IReadOnlyList<string>> GetAuthorsAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Quotes
            .AsNoTracking()
            .Where(q => q.Author.StartsWith("PerfTest_"))
            .Select(q => q.Author)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PerformanceQuoteDto>> GetQuotesByAuthorAsync(
    string author,
    CancellationToken cancellationToken)
    {
        return await dbContext.Quotes
            .AsNoTracking()
            .Where(q => q.Author == author)
            .Select(q => new PerformanceQuoteDto(
                q.Id,
                q.Author,
                q.Text))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PerformanceQuoteDto>>
        GetPerformanceQuotesAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Quotes
            .AsNoTracking()
            .Where(q => q.Author.StartsWith("PerfTest_"))
            .Select(q => new PerformanceQuoteDto(
                q.Id,
                q.Author,
                q.Text))
            .ToListAsync(cancellationToken);
    }
}
