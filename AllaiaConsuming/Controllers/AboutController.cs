using Microsoft.AspNetCore.Mvc;

namespace AllaiaConsuming.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
