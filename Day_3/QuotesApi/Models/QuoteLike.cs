
namespace QuotesApi.Models;

public sealed class QuoteLike
{
    public int QuoteId { get; private set; }

    public int UserId { get; private set; }

    public DateTimeOffset LikedAt { get; private set; }

    private QuoteLike()
    {
        // Required by EF Core.
    }

    public QuoteLike(
        int quoteId,
        int userId,
        DateTimeOffset likedAt)
    {
        if (quoteId <= 0)
            throw new ArgumentOutOfRangeException(nameof(quoteId));

        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId));

        QuoteId = quoteId;
        UserId = userId;
        LikedAt = likedAt;
    }
}
