
namespace QuotesApi.Abstractions;

public interface IQuoteLikeService
{
    Task<bool> LikeAsync(
        int quoteId,
        int userId,
        CancellationToken cancellationToken);

    Task<bool> UnlikeAsync(
        int quoteId,
        int userId,
        CancellationToken cancellationToken);

    Task<QuoteLikeStatus?> GetStatusAsync(
        int quoteId,
        int userId,
        CancellationToken cancellationToken);
}

public sealed record QuoteLikeStatus(
    int LikeCount,
    bool IsLikedByCurrentUser);
