namespace QuotesApi.Models;

public sealed record QuoteReadModel(
    int Id,
    string Author,
    string Text,
    int LikeCount,
    bool IsLikedByCurrentUser);
