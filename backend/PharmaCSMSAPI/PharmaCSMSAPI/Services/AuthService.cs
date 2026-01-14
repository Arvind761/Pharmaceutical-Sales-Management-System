using Microsoft.EntityFrameworkCore;
using PharmaCSMSAPI.Data;
using PharmaCSMSAPI.DTOs;
using PharmaCSMSAPI.Models;
using System.Security.Claims;

namespace PharmaCSMSAPI.Services
{
    public class AuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtService _jwt;

        public AuthService(ApplicationDbContext context, JwtService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        // ================= REGISTER =================
        public string Register(RegisterRequest req, string role)
        {
            if (_context.Users.Any(u => u.Email == req.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                FirstName = req.FirstName,
                LastName = req.LastName,
                Gender = req.Gender,
                State = req.State,
                City = req.City,
                Email = req.Email,
                Phone = req.Phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                Role = role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return $"{role} registered successfully";
        }

        // ================= LOGIN =================
        public object Login(LoginRequest req, string expectedRole)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == req.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                throw new Exception("Invalid email or password");

            // 🔒 Ensure user role matches login endpoint
            if (user.Role != expectedRole)
                throw new Exception($"You are not authorized as {expectedRole}");

            var token = _jwt.GenerateToken(user);

            return new
            {
                userId = user.UserId,
                name = $"{user.FirstName} {user.LastName}",
                email = user.Email,
                role = user.Role,
                token
            };
        }
    }
}
