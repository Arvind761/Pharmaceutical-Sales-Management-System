namespace PharmaCSMSAPI.DTOs
{
    public class UpdateUserRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }       // Added
        public string Phone { get; set; }
        public string Gender { get; set; }      // Added
        public string City { get; set; }
        public string State { get; set; }
    }
}
