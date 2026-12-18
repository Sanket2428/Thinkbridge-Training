namespace EFCoreLearning.DTOs;

public sealed record ProductProjectionDto(
    int Id,
    string Name,
    decimal Price,
    string Category);