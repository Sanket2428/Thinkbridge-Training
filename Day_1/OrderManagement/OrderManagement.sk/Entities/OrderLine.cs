namespace OrderManagement.Entities
{
    public class OrderLine
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }

        public decimal Total => Quantity * Price;
        private OrderLine() { }
        public OrderLine( int productId, int quantity, decimal price)
        {
            // productId must be greater than 0
            if (productId <= 0)
                throw new ArgumentException("ProductId must be greater than 0");
            // quantity must be greater than 0
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0");
            // price must be greater than or equal to 0
            if (price < 0)
                throw new ArgumentException("Price must be a non-negative value");
            this.ProductId = productId;
            Quantity = quantity;
            Price = price;
        }
    }
}