
using EFCoreLearning.Abstractions;
using EFCoreLearning.Data;
using EFCoreLearning.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreLearning.Data.Seeding;

public sealed class ProductSeeder(
    AppDbContext context,
    IClock clock)
{
    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        // Check whether products already exist.
        var hasProducts = await context.Products
            .IgnoreQueryFilters()
            .AnyAsync(cancellationToken);

        if (hasProducts)
        {
            Console.WriteLine("Products already exist. Seeding skipped.");
            return;
        }

        const int totalProducts = 10_000;
        const int batchSize = 100;

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        var categories = new[]
        {
            "Electronics",
            "Clothing",
            "Furniture",
            "Books",
            "Sports"
        };

        for (int start = 1; start <= totalProducts; start += batchSize)
        {
            var products = new List<Product>();

            int end = Math.Min(start + batchSize - 1, totalProducts);

            for (int i = start; i <= end; i++)
            {
                var product = Product.Create(
                    name: $"Product-{i:D5}",
                    price: 100m + (i % 500) * 10m,
                    description: $"Description for product {i}",
                    quantity: (i % 100) + 1,
                    category: categories[(i - 1) % categories.Length],
                    clock: clock);

                products.Add(product);
            }

            await context.Products.AddRangeAsync(
                products,
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            Console.WriteLine(
                $"Inserted products: {end}/{totalProducts}");
        }

        await transaction.CommitAsync(cancellationToken);

        Console.WriteLine("10,000 products seeded successfully!");
    }
}
