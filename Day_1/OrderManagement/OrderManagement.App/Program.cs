
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Entities;
using OrderManagement.Infrastructure.Data;
using OrderManagement.Infrastructure.Repositories;
using OrderManagement.Repositories;

var services = new ServiceCollection();

services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlite("Data Source=orders.db"));

services.AddScoped<IOrderRepository, OrderRepository>();

using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();

var repository = scope.ServiceProvider
    .GetRequiredService<IOrderRepository>();

var db = scope.ServiceProvider
    .GetRequiredService<OrderDbContext>();

// Apply database migrations
await db.Database.MigrateAsync();

Console.WriteLine("Database migration completed!");

// Create a new Order
var order = new Order(customerId: 101);

// Add OrderLines
order.AddOrderLine(productId: 1, quantity: 2, price: 500);
order.AddOrderLine(productId: 2, quantity: 3, price: 200);

// Save Order to SQLite
await repository.AddAsync(order);
await repository.SaveChangesAsync();

Console.WriteLine("--------------------------------");
Console.WriteLine("ORDER DETAILS");
Console.WriteLine("--------------------------------");

Console.WriteLine($"Order ID: {order.Id}");
Console.WriteLine($"Customer ID: {order.CustomerId}");
Console.WriteLine($"Total Amount: {order.Total}");

// Retrieve saved Order
var savedOrder = await repository.GetByIdAsync(order.Id);

if (savedOrder != null)
{
    Console.WriteLine($"Retrieved Order ID: {savedOrder.Id}");
    Console.WriteLine($"Number of Order Lines: {savedOrder.OrderLines.Count}");
    Console.WriteLine("Order saved and retrieved successfully!");
}
else
{
    Console.WriteLine("Order retrieval failed!");
}
