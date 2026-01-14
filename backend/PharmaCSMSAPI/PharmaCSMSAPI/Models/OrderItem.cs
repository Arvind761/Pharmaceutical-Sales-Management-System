namespace PharmaCSMSAPI.Models
{
    public class OrderItem
    {

        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        public decimal Price { get; set; }
        public int OrderedQuantity { get; set; }
        public int AvailableQuantityBefore { get; set; }

        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
