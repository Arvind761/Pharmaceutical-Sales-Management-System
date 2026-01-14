using Microsoft.AspNetCore.Mvc;
using PharmaCSMSAPI.DTOs;
using PharmaCSMSAPI.Models;
using PharmaCSMSAPI.Services;

namespace PharmaCSMSAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _service;

        public AuthController(AuthService service)
        {
            _service = service;
        }

        // ================= ADMIN =================
        [HttpPost("admin/register")]
        public IActionResult AdminRegister(RegisterRequest req)
            => Ok(_service.Register(req, Roles.Admin));

        [HttpPost("admin/login")]
        public IActionResult AdminLogin(LoginRequest req)
            => Ok(_service.Login(req, Roles.Admin));

        // ================= DISTRIBUTOR =================
        [HttpPost("distributor/register")]
        public IActionResult DistributorRegister(RegisterRequest req)
            => Ok(_service.Register(req, Roles.Distributor));

        [HttpPost("distributor/login")]
        public IActionResult DistributorLogin(LoginRequest req)
            => Ok(_service.Login(req, Roles.Distributor));

        // ================= SELLER =================
        [HttpPost("seller/register")]
        public IActionResult SellerRegister(RegisterRequest req)
            => Ok(_service.Register(req, Roles.Seller));

        [HttpPost("seller/login")]
        public IActionResult SellerLogin(LoginRequest req)
            => Ok(_service.Login(req, Roles.Seller));
    }
}
