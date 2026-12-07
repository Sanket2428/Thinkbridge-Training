
using OrderRefactoring_1.DTOs;

namespace OrderRefactoring_1.Services
{
    public interface IOrderService
    {
        Task<CreateOrderResponse> CreateOrderAsync(
            CreateOrderRequest request,
            CancellationToken cancellationToken);
    }
}
