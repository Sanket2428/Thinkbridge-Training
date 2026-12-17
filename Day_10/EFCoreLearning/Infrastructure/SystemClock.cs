
using EFCoreLearning.Abstractions;

namespace EFCoreLearning.Infrastructure;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
