namespace OrderRefactoring_1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public DateTime CreatedOn { get; set; }
        public string Status { get; set; } = "";
        public string ShippingAddress { get; set; } = "";
        public decimal SubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal ShippingCharge { get; set; }
        public decimal GrandTotal { get; set; }
        public string Notes { get; set; } = "";
        public List<OrderItem> Items { get; set; } = new();
    }
}