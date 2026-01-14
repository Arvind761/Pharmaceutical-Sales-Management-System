using Microsoft.AspNetCore.Mvc;

namespace PharmaCSMSAPI.Controllers
{
    public class SellerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
