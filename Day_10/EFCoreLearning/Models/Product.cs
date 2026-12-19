
using EFCoreLearning.Abstractions;

namespace EFCoreLearning.Models;

public class Product
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public string? Description { get; private set; }

    public int Quantity { get; private set; }

    public string Category { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    private Product() { }
    public static Product Create(
        string name,
        decimal price,
        string? description,
        int quantity,
        string category,
        IClock clock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        ArgumentNullException.ThrowIfNull(clock);

        return new Product
        {
            Name = name,
            Price = price,
            Description = description,
            Quantity = quantity,
            Category = category,
            CreatedAt = clock.UtcNow,
            IsDeleted = false
        };
    }
    public void Update(
        string name,
        decimal price,
        string? description,
        int quantity,
        string category,
        IClock clock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        ArgumentNullException.ThrowIfNull(clock);

        Name = name;
        Price = price;
        Description = description;
        Quantity = quantity;
        Category = category;
        UpdatedAt = clock.UtcNow;
    }
    public void Delete(IClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);

        IsDeleted = true;
        UpdatedAt = clock.UtcNow;
    }
    public void Restore(IClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);

        IsDeleted = false;
        UpdatedAt = clock.UtcNow;
    }
}
