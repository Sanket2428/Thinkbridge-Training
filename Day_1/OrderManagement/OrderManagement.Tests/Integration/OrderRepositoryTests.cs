
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Infrastructure.Data;
using OrderManagement.Infrastructure.Repositories;
using OrderManagement.Entities;
using Xunit;

namespace OrderManagement.Tests.Integration;

public class OrderRepositoryTests
{
    [Fact]
    public async Task AddOrderAsync_ShouldSaveAndRetrieveOrderWithLines()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseSqlite(connection)
            .Options;

        int orderId;

        // Save order
        await using (var context = new OrderDbContext(options))
        {
            await context.Database.EnsureCreatedAsync();

            var repository = new OrderRepository(context);

            var order = new Order(customerId: 101);

            order.AddOrderLine(1, 2, 500);
            order.AddOrderLine(2, 3, 200);

            await repository.AddAsync(order);
            await repository.SaveChangesAsync();

            orderId = order.Id;
        }

        // Retrieve order using a fresh DbContext
        await using (var context = new OrderDbContext(options))
        {
            var repository = new OrderRepository(context);

            var savedOrder = await repository.GetByIdAsync(orderId);

            Assert.NotNull(savedOrder);
            Assert.Equal(101, savedOrder.CustomerId);
            Assert.Equal(2, savedOrder.OrderLines.Count);
            Assert.Equal(1600, savedOrder.Total);
        }
    }
}
