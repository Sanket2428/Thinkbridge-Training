
namespace QuotesApi.Repositories;

public interface IPerformanceRepository
{
    Task<IReadOnlyList<string>> GetAuthorsAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PerformanceQuoteDto>> GetQuotesByAuthorAsync(
        string author,
        CancellationToken cancellationToken);
    
    Task<IReadOnlyList<PerformanceQuoteDto>>
        GetPerformanceQuotesAsync(CancellationToken cancellationToken);
}

public sealed record PerformanceQuoteDto(
    int Id,
    string Author,
    string Text);
