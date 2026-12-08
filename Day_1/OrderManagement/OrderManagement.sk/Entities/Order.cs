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

        public void RemoveOrderLine(int id)
        {
            var orderLine = orderLines.FirstOrDefault(ol => ol.Id == id);
            if (orderLine != null)
            {
                orderLines.Remove(orderLine);
            }
            else
            {
                throw new ArgumentException("OrderLine with the specified Id does not exist.");
            }
        }
        public decimal Total => orderLines.Sum(ol => ol.Total);
    }
}