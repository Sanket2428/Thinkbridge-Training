namespace EFCoreLearning.DTOs;

public sealed record ProductQueryResult(
    string QueryType,
    int ProductCount,
    int TrackedEntityCount,
    double ElapsedMilliseconds);