using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaCSMSAPI.Data;
using PharmaCSMSAPI.DTOs;
using PharmaCSMSAPI.Models;
using System.Security.Claims;

namespace PharmaCSMSAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= GET ALL USERS (Admin Only) =================
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }

        // ================= GET SINGLE USER =================
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            int loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            if (loggedInUserId != id && !User.IsInRole("Admin"))
                return Unauthorized();

            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            return Ok(user);
        }

        // ================= UPDATE USER =================
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateUserRequest userDto)
        {
            int loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            // Allow update if logged-in user is admin or the user themselves
            if (loggedInUserId != id && !User.IsInRole("Admin"))
                return Unauthorized();

            var dbUser = _context.Users.Find(id);
            if (dbUser == null) return NotFound();

            // Update fields
            dbUser.FirstName = userDto.FirstName;
            dbUser.LastName = userDto.LastName;
            dbUser.Email = userDto.Email;
            dbUser.Phone = userDto.Phone;
            dbUser.Gender = userDto.Gender;
            dbUser.City = userDto.City;
            dbUser.State = userDto.State;

            _context.SaveChanges();
            return Ok(dbUser);
        }

        // ================= DELETE USER (Admin Only) =================
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();
            return Ok(new { message = "User deleted successfully" });
        }

        // ================= CREATE USER (Admin Only) =================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(UpdateUserRequest userDto)
        {
            var newUser = new User
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                Phone = userDto.Phone,
                Gender = userDto.Gender,
                City = userDto.City,
                State = userDto.State
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();
            return Ok(newUser);
        }
    }
}
