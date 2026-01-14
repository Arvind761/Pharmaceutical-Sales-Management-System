using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaCSMSAPI.Services;

namespace PharmaCSMSAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : Controller
    {
        private readonly UserService _service;

        public AdminController(UserService service)
        {
            _service = service;
        }

        [HttpGet("distributors")]
        public IActionResult GetDistributors()
            => Ok(_service.GetByRole("Distributor"));

        [HttpGet("sellers")]
        public IActionResult GetSellers()
            => Ok(_service.GetByRole("Seller"));

    }
}
