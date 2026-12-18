
using QuotesApi.Repositories;

namespace QuotesApi.Services;

public interface IPerformanceService
{
    Task<IReadOnlyList<PerformanceAuthorDto>> GetSlowAuthorsAsync(
        CancellationToken cancellationToken);
    Task<IReadOnlyList<PerformanceAuthorDto>>
        GetPerformanceQuotesAsync(CancellationToken cancellationToken);
}

public sealed record PerformanceAuthorDto(
    string Author,
    IReadOnlyList<PerformanceQuoteDto> Quotes);
