using Microsoft.AspNetCore.Mvc;

namespace AllaiaConsuming.Controllers
{
	public class HelpController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
