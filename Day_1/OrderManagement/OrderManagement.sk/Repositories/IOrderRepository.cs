
using OrderManagement.Entities;

namespace OrderManagement.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);

    Task AddAsync(Order order);

    Task SaveChangesAsync();
}
