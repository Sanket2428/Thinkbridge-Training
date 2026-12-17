using EFCoreLearning.DTOs;
using EFCoreLearning.Services.Interfaces;
using EFCoreLearning.Repositories.Interfaces;
using System.Diagnostics;
using EFCoreLearning.Models;
using EFCoreLearning.Repositories;

namespace EFCoreLearning.Services;
public sealed class ProductService(IProductRepository productRepo) : IProductService
{
    public async Task<ProductQueryResult> GetAllTrackingAsync(CancellationToken cancellationToken = default)
    {
        var stopWatch = Stopwatch.StartNew();
        var products = await productRepo.GetAllTrackingAsync(cancellationToken);
        stopWatch.Stop();
        var trackedCount = productRepo.GetTrackedProductCount();

        return new ProductQueryResult(
            "Tracking",
            products.Count,
            trackedCount,
            stopWatch.Elapsed.TotalMilliseconds);
    }
    public async Task<ProductQueryResult> GetAllNoTrackingAsync(CancellationToken cancellationToken = default)
    {
        var stopWatch = Stopwatch.StartNew();
        var products = await productRepo.GetAllNoTrackingAsync(cancellationToken);
        stopWatch.Stop();
        var trackedCount = productRepo.GetTrackedProductCount();
        return new ProductQueryResult(
            "No-Tracking",
            products.Count,
            trackedCount,
            stopWatch.Elapsed.TotalMilliseconds);
    }
    public async Task<ProductQueryResult> GetAllNoTrackingWithIdentityResolutionAsync(CancellationToken cancellationToken = default)
    {
        var stopWatch = Stopwatch.StartNew();
        var products = await productRepo.GetAllNoTrackingWithIdentityResolutionAsync(cancellationToken);
        stopWatch.Stop();
        var trackedCount = productRepo.GetTrackedProductCount();
        return new ProductQueryResult(
            "No-Tracking-With-Identity-Resolution",
            products.Count,
            trackedCount,
            stopWatch.Elapsed.TotalMilliseconds);
    }
    public async Task<ProductQueryResult> GetProductsProjectedAsync(
    CancellationToken cancellationToken = default)
    {
        var stopWatch = Stopwatch.StartNew();
        var products = await productRepo.GetProductsProjectedAsync(cancellationToken);
        stopWatch.Stop();
        var trackedCount = productRepo.GetTrackedProductCount();
        return new ProductQueryResult
        (
            "Projection",
            products.Count,
            trackedCount,
            stopWatch.Elapsed.TotalMilliseconds);
    }
    public async Task<List<Product>> GetProductsWithCustomFilterAsync(
    CancellationToken cancellationToken = default)
    {
        return await productRepo.GetProductsWithCustomFilterAsync(
            cancellationToken);
    }
    public async Task<bool> TestTrackingIdentityResolutionAsync( int productId, CancellationToken cancellationToken = default)
    {
        return await productRepo.TestTrackingIdentityResolutionAsync(productId, cancellationToken);
    }
}