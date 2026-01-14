
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace PharmaCSMSAPI.Models

{
    public class Medicine
    {
        [Key]
        public int MedicineId { get; set; }

        [Required]
        public string MedicineName { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public DateTime MfgDate { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        
    }
}
