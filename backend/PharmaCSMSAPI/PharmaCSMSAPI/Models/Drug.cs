using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaCSMSAPI.Models
{
    public class Drug
    {
        [Key]
        public int DrugId { get; set; }

        [Required]
        public string DrugName { get; set; }

        [Required]
        public int Quantity { get; set; }

        public string QuantityType { get; set; }

        [Required]
        public DateTime MfgDate { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        public int DistributorId { get; set; }
    }
}
