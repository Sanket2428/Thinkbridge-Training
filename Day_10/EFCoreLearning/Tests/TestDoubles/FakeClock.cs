
using EFCoreLearning.Abstractions;

namespace EFCoreLearning.Tests.TestDoubles;

public sealed class FakeClock(DateTimeOffset utcNow) : IClock
{
    public DateTimeOffset UtcNow { get; } = utcNow;
}
