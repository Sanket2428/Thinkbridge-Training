
using OrderRefactoring_1.Models;

namespace OrderRefactoring_1.Repositories
{
    public interface IOrderRepository
    {
        Task<Customer?> GetCustomerByIdAsync(
            int customerId,
            CancellationToken cancellationToken);

        Task<List<Product>> GetProductsByIdsAsync(
            List<int> productIds,
            CancellationToken cancellationToken);

        Task SaveOrderAsync(
            Order order,
            CancellationToken cancellationToken);
    }
}
