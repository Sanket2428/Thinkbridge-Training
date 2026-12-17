
namespace EFCoreLearning.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
