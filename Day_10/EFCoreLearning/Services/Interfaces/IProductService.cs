using EFCoreLearning.DTOs;
namespace EFCoreLearning.Services.Interfaces;
using System.Collections.Generic;
using EFCoreLearning.Models;
public interface IProductService
{
    Task<ProductQueryResult> GetAllTrackingAsync(CancellationToken cancellationToken = default);
    Task<ProductQueryResult> GetAllNoTrackingAsync(CancellationToken cancellationToken = default);
    Task<ProductQueryResult> GetAllNoTrackingWithIdentityResolutionAsync(CancellationToken cancellationToken = default);
    Task<ProductQueryResult> GetProductsProjectedAsync( CancellationToken cancellationToken = default);
    Task<List<Product>> GetProductsWithCustomFilterAsync( CancellationToken cancellationToken = default);
    Task<bool> TestTrackingIdentityResolutionAsync( int productId, CancellationToken cancellationToken = default);
}