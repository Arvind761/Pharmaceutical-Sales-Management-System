using PharmaCSMSAPI.Data;
using PharmaCSMSAPI.DTOs;
using PharmaCSMSAPI.Models;
namespace PharmaCSMSAPI.Services
{
    public class UserService
    {

        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<User> GetByRole(string role)
            => _context.Users.Where(x => x.Role == role).ToList();

        public void Update(int id, UpdateUserRequest req)
        {
            var user = _context.Users.Find(id);
            if (user == null) throw new Exception("User not found");

            user.FirstName = req.FirstName;
            user.LastName = req.LastName;
            user.State = req.State;
            user.City = req.City;
            user.Phone = req.Phone;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) throw new Exception("User not found");

            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }
}
