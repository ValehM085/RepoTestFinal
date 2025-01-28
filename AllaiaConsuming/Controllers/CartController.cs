using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.Controllers
{
	public class CartController : Controller
	{
		private readonly IHttpContextAccessor _contextAccessor;
		public CartController(IHttpContextAccessor contextAccessor)
		{
			_contextAccessor = contextAccessor;
		}
		public string GetTokenFromCookie()
		{
			var token = _contextAccessor.HttpContext.Request.Cookies["authToken"];
			if (string.IsNullOrEmpty(token)) return null;

			return token;
		}
		public async Task<IActionResult> Index()
		{
			bool tokenExpired;
			using (var httpClient = new HttpClient())
			{
				using (var response = await httpClient.GetAsync($"https://localhost:7058/api/ui/Token/IsTokenExpired?token={GetTokenFromCookie()}"))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					tokenExpired = JsonConvert.DeserializeObject<bool>(apiResponse);
				}

			}
			if (tokenExpired)
			{
				return RedirectToAction("Index", "Account");
			}
			

			ViewBag.Title = "Allaia/Cart";
			return View();
		}
	}
}
