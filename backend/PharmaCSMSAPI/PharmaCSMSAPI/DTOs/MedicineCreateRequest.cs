using System.ComponentModel.DataAnnotations;

namespace PharmaCSMSAPI.DTOs
{
    public class MedicineCreateRequest
    {
        public string MedicineName { get; set; }
        public int Quantity { get; set; }
        public DateTime MfgDate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
