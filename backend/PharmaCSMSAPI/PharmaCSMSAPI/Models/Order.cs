namespace PharmaCSMSAPI.Models
{
    public class Order
    {

        public int OrderId { get; set; }
        public int SellerId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Placed";

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
