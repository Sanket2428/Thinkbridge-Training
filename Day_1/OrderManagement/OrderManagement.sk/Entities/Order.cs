namespace OrderManagement.Entities
{
    public class Order
    {
        public int Id { get; private set; }
        public int CustomerId { get; private set; }
        private readonly List<OrderLine> orderLines = new();
        public IReadOnlyList<OrderLine> OrderLines => orderLines.AsReadOnly();
        private Order() { }
        public Order(int customerId)
        {
            // customerId must be greater than 0
            if (customerId <= 0)
                throw new ArgumentException("CustomerId is invalid.");
            this.CustomerId = customerId;
        }
        public void AddOrderLine(int productId, int quantity, decimal price)
        {
            var orderLine = new OrderLine(productId, quantity, price);
            orderLines.Add(orderLine);
        }

        
        public void RemoveOrderLine(OrderLine orderLine)
        {
            ArgumentNullException.ThrowIfNull(orderLine);

            if (!orderLines.Remove(orderLine))
            {
                throw new InvalidOperationException(
                    "OrderLine does not belong to this Order.");
            }
        }

        public decimal Total => orderLines.Sum(ol => ol.Total);
    }
}