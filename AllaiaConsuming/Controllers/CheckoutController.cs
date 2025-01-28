using AllaiaConsuming.Helpers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Transactions;

namespace AllaiaConsuming.Controllers
{
	public class CheckoutController : Controller
	{
		private readonly IHttpContextAccessor _contextAccessor;
		public CheckoutController(IHttpContextAccessor contextAccessor)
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
            Token userToken;
            double cartTotal;

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"https://localhost:7058/api/ui/Token/IsTokenExpired?token={GetTokenFromCookie()}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    tokenExpired = JsonConvert.DeserializeObject<bool>(apiResponse);
                }

                using (var response = await httpClient.GetAsync($"https://localhost:7058/api/ui/Token/DecodeToken/decode?token={GetTokenFromCookie()}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    userToken = JsonConvert.DeserializeObject<Token>(apiResponse);
                }

                using (var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/Account/GetUserCartTotal/{userToken.Id}"))

                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    cartTotal = JsonConvert.DeserializeObject<double>(apiResponse);
                }

            }

            if (tokenExpired)
            {
                return RedirectToAction("Index", "Account");
            }

            if (cartTotal == 0)
            {
                return RedirectToAction("Index", "Shop");
            }

            ViewBag.Title = "Allaia/Checkout";
            return View();
        }

    }
}
