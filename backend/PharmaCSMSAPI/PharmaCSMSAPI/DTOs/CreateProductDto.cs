namespace PharmaCSMSAPI.DTOs
{
    public class CreateProductDto
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string Category { get; set; }
        public string DosageForm { get; set; }
        public string Strength { get; set; }
        public string BatchNumber { get; set; }
        public DateTime ManufactureDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal MRP { get; set; }
        public decimal SellingPrice { get; set; }
        public int Quantity { get; set; }
        public string ProductImageUrl { get; set; }
        public string Description { get; set; }
    }
}
