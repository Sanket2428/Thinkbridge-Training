using EFCoreLearning.Data;
using EFCoreLearning.Models;
using EFCoreLearning.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using EFCoreLearning.DTOs;
namespace EFCoreLearning.Repositories;
public sealed class ProductRepository(AppDbContext context) : IProductRepository
{
    private static bool HasExpensiveName(string name)
    {
        return name.Contains("Premium", StringComparison.OrdinalIgnoreCase);
    }
    public async Task<List<Product>> GetAllTrackingAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Products.ToListAsync(cancellationToken);
    }
    public async Task<List<Product>> GetAllNoTrackingAsync(CancellationToken cancellationToken = default)
    {
        return await context.Products
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    public async Task<List<Product>> GetAllNoTrackingWithIdentityResolutionAsync(CancellationToken cancellationToken = default)
    {
        return await context.Products
            .AsNoTrackingWithIdentityResolution()
            .ToListAsync(cancellationToken);
    }
    public int GetTrackedProductCount()
    {
        return context.ChangeTracker.Entries<Product>().Count();
    }

    public async Task<List<ProductProjectionDto>> GetProductsProjectedAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Products
            .Select(p => new ProductProjectionDto(
                p.Id,
                p.Name,
                p.Price,
                p.Category))
            .ToListAsync();
    }
    public async Task<List<Product>> GetProductsWithCustomFilterAsync(
    CancellationToken cancellationToken = default)
    {
        return await context.Products
            .Where(p => p.Name.Contains("Premium"))
            .ToListAsync(cancellationToken);
    }
    public async Task<bool> TestTrackingIdentityResolutionAsync( int productId, CancellationToken cancellationToken = default)
    {
        // var firstProduct = await context.Products
        //     .AsNoTracking()
        //     .SingleAsync(p => p.Id == productId, cancellationToken);

        // var secondProduct = await context.Products
        //     .AsNoTracking()
        //     .SingleAsync(p => p.Id == productId, cancellationToken);

        // return ReferenceEquals(firstProduct, secondProduct);
        var firstProduct = await context.Products
        .AsNoTrackingWithIdentityResolution()
        .SingleAsync(p => p.Id == productId, cancellationToken);

    var secondProduct = await context.Products
        .AsNoTrackingWithIdentityResolution()
        .SingleAsync(p => p.Id == productId, cancellationToken);

    var sameInstance = ReferenceEquals(firstProduct, secondProduct);

    var trackedCount = context.ChangeTracker
        .Entries<Product>()
        .Count();

    return sameInstance && trackedCount == 0;
    }
}