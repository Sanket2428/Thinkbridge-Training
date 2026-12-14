
namespace QuotesApi.ValueObject;

public sealed record CollectionItem(
    int QuoteId,
    DateTimeOffset AddedAt
);
