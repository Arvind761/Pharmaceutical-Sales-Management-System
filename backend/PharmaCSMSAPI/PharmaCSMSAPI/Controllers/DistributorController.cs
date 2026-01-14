using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PharmaCSMSAPI.Controllers
{
    public class DistributorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
