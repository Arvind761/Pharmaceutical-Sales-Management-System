using System.ComponentModel.DataAnnotations;

namespace PharmaCSMSAPI.Models
{
    public class User
    {

        [Key]
        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string Gender { get; set; }
        public string State { get; set; }
        public string City { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string Phone { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // Admin | Distributor | Seller

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
