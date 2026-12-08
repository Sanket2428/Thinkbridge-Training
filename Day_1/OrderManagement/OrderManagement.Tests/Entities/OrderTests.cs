
using OrderManagement.Entities;

namespace OrderManagement.Tests.Entities;

public class OrderTests
{
    [Fact]
    public void AddOrderLine_ShouldAddLineToOrder()
    {
        // Arrange
        var order = new Order(customerId: 101);

        // Act
        order.AddOrderLine(1, 2, 500);

        // Assert
        Assert.Single(order.OrderLines);
    }

    [Fact]
    public void Total_ShouldCalculateCorrectAmount()
    {
        // Arrange
        var order = new Order(customerId: 101);

        // Act
        order.AddOrderLine(1, 2, 500);
        order.AddOrderLine(2, 3, 200);

        // Assert
        Assert.Equal(1600, order.Total);
    }

    [Fact]
    public void AddOrderLine_ShouldRejectInvalidQuantity()
    {
        // Arrange
        var order = new Order(customerId: 101);

        // Act and Assert
        Assert.Throws<ArgumentException>(() =>
            order.AddOrderLine(1, 0, 500));
    }

    [Fact]
    public void Constructor_ShouldRejectInvalidCustomerId()
    {
        Assert.Throws<ArgumentException>(() =>
            new Order(0));
    }
}
