
namespace OrderRefactoring_1.DTOs
{
    public class CreateOrderResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public DateTime CreatedOn { get; set; }
        public string Status { get; set; } = "";
        public string ShippingAddress { get; set; } = "";

        public List<OrderItemResponse> Items { get; set; } = new();

        public int ItemCount { get; set; }
        public List<string> ProductNames { get; set; } = new();

        public decimal SubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal Shipping { get; set; }
        public decimal GrandTotal { get; set; }

        public decimal? AvailableCredit { get; set; }
    }
}
