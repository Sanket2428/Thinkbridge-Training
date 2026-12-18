
using QuotesApi.Repositories;

namespace QuotesApi.Services;

public sealed class PerformanceService(
    IPerformanceRepository repository) : IPerformanceService
{
    public async Task<IReadOnlyList<PerformanceAuthorDto>> GetSlowAuthorsAsync(
        CancellationToken cancellationToken)
    {
        var authors = await repository.GetAuthorsAsync(cancellationToken);

        var result = new List<PerformanceAuthorDto>();

        foreach (var author in authors)
        {
            var quotes = await repository.GetQuotesByAuthorAsync(
                author,
                cancellationToken);

            result.Add(new PerformanceAuthorDto(author, quotes));
        }

        return result;
    }
    public async Task<IReadOnlyList<PerformanceAuthorDto>>
        GetPerformanceQuotesAsync(CancellationToken cancellationToken)
    {
        var quotes = await repository.GetPerformanceQuotesAsync(
            cancellationToken);

        return quotes
            .GroupBy(q => q.Author)
            .Select(group => new PerformanceAuthorDto(
                group.Key,
                group.ToList()))
            .ToList();
    }
}
