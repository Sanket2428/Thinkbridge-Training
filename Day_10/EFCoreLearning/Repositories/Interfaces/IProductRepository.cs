using EFCoreLearning.Models;
using EFCoreLearning.DTOs;
namespace EFCoreLearning.Repositories.Interfaces;
public interface IProductRepository
{
    Task<List<Product>> GetAllTrackingAsync( CancellationToken cancellationToken = default);
    Task<List<Product>> GetAllNoTrackingAsync( CancellationToken cancellationToken = default);
    Task<List<Product>> GetAllNoTrackingWithIdentityResolutionAsync( CancellationToken cancellationToken = default);
    int GetTrackedProductCount();
    Task<List<ProductProjectionDto>> GetProductsProjectedAsync( CancellationToken cancellationToken = default);
    Task<List<Product>> GetProductsWithCustomFilterAsync( CancellationToken cancellationToken = default);
    Task<bool> TestTrackingIdentityResolutionAsync( int productId, CancellationToken cancellationToken = default);
}