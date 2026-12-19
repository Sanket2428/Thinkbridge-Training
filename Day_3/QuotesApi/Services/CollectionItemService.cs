using QuotesApi.Abstractions;
using QuotesApi.Models;


namespace QuotesApi.Services;

public sealed class CollectionItemService
{
    private readonly IClock _clock;

    public CollectionItemService(IClock clock)
    {
        _clock = clock;
    }

    public void AddItem(Collection collection, int quoteId)
    {
        collection.AddItem(quoteId, _clock.UtcNow);
    }

    public void RemoveItem(Collection collection, int quoteId)
    {
        collection.RemoveItem(quoteId, _clock.UtcNow);
    }
}