
using Microsoft.Extensions.Logging.Abstractions;
using OrderRefactoring_1.DTOs;
using OrderRefactoring_1.Models;
using OrderRefactoring_1.Repositories;
using OrderRefactoring_1.Services;
using OrderRefactoring_1.Services.Coupons;

namespace OrderRefactoring_1.Tests;

public class UnitTest1
{
    // Test 1: Negative quantity must be rejected
    [Fact]
    public async Task CreateOrderAsync_RejectsNegativeQuantityBeforeRepositoryAccess()
    {
        var service = new OrderService(
            new UnexpectedOrderRepository(),
            NullLogger<OrderService>.Instance,
            Array.Empty<ICouponDiscountStrategy>());

        var request = CreateRequest(-1);

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateOrderAsync(request, CancellationToken.None));

        Assert.Equal(
            "Product ID and quantity must be valid.",
            exception.Message);
    }

    // Test 2: Zero quantity must be rejected
    [Fact]
    public async Task CreateOrderAsync_RejectsZeroQuantityBeforeRepositoryAccess()
    {
        var service = new OrderService(
            new UnexpectedOrderRepository(),
            NullLogger<OrderService>.Instance,
            Array.Empty<ICouponDiscountStrategy>());

        var request = CreateRequest(0);

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateOrderAsync(request, CancellationToken.None));

        Assert.Equal(
            "Product ID and quantity must be valid.",
            exception.Message);
    }

    // Test 3: Positive quantity must create an order
    [Fact]
    public async Task CreateOrderAsync_AcceptsPositiveQuantity()
    {
        var repository = new FakeOrderRepository();

        var service = new OrderService(
            repository,
            NullLogger<OrderService>.Instance,
            Array.Empty<ICouponDiscountStrategy>());

        var request = CreateRequest(2);

        var response = await service.CreateOrderAsync(
            request, CancellationToken.None);

        Assert.True(response.Success);
        Assert.Equal(1, response.CustomerId);
        Assert.Equal(2, response.ItemCount);
        Assert.Single(response.Items);
        Assert.Equal(2, response.Items[0].Quantity);
        Assert.Equal(100000m, response.SubTotal);
        Assert.True(repository.OrderSaved);
    }

    private static CreateOrderRequest CreateRequest(int quantity)
    {
        return new CreateOrderRequest
        {
            CustomerId = 1,
            ShippingAddress = "123 Main Street",
            Items = new List<CreateOrderLine>
            {
                new() { ProductId = 1, Quantity = quantity }
            }
        };
    }

    private sealed class UnexpectedOrderRepository : IOrderRepository
    {
        public Task<Customer?> GetCustomerByIdAsync(
            int customerId, CancellationToken cancellationToken)
            => throw new InvalidOperationException(
                "Repository should not be called.");

        public Task<List<Product>> GetProductsByIdsAsync(
            List<int> productIds, CancellationToken cancellationToken)
            => throw new InvalidOperationException(
                "Repository should not be called.");

        public Task SaveOrderAsync(
            Order order, CancellationToken cancellationToken)
            => throw new InvalidOperationException(
                "Repository should not be called.");
    }

    private sealed class FakeOrderRepository : IOrderRepository
    {
        public bool OrderSaved { get; private set; }

        public Task<Customer?> GetCustomerByIdAsync(
            int customerId, CancellationToken cancellationToken)
        {
            return Task.FromResult<Customer?>(new Customer
            {
                Id = 1,
                Name = "Ganesh",
                Email = "ganesh@gmail.com",
                IsActive = true,
                CreditLimit = 500000,
                CurrentBalance = 0
            });
        }

        public Task<List<Product>> GetProductsByIdsAsync(
            List<int> productIds, CancellationToken cancellationToken)
        {
            return Task.FromResult(new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 50000,
                    StockQuantity = 10,
                    IsAvailable = true
                }
            });
        }

        public Task SaveOrderAsync(
            Order order, CancellationToken cancellationToken)
        {
            OrderSaved = true;
            order.Id = 1;
            return Task.CompletedTask;
        }
    }
}
