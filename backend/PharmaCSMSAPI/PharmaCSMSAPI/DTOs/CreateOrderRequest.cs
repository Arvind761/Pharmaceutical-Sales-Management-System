namespace PharmaCSMSAPI.DTOs
{
    public class CreateOrderRequest
    {
        public int SellerId { get; set; }
        public List<OrderProductDto> Products { get; set; }
    }
}
