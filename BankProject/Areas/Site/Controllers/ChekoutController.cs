using Microsoft.AspNetCore.Mvc;

namespace FurShield.Areas.Site.Controllers
{
    public class ChekoutController : Controller
    {
        public IActionResult Cart()
        {
            return View();
        }
        public IActionResult Checkout()
        {
            return View();
        }
    }
}
