using AllaiaConsuming.Helpers;
using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.Controllers
{
	public class AccountController : Controller
	{
		private readonly IHttpContextAccessor _contextAccessor;
        public AccountController(IHttpContextAccessor contextAccessor)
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
			if (!tokenExpired)
			{
				return RedirectToAction("Index", "Home");
			}

			ViewBag.Title = "Allaia/Account";
			return View();
		}
		public async Task<IActionResult> Profile()
		{
			bool tokenExpired;
            Token userToken;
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
            }
			if (tokenExpired)
			{
				return RedirectToAction("Index", "Home");
			}

			ViewBag.Title = "Allaia/Account/Profile";
			return View(userToken);
		}
        public async Task<IActionResult> Orders()
        {
            bool tokenExpired;
			IEnumerable<OrdersVM> orders;
            Token userToken;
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
                using (var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/Account/GetAllOrdersByUserId/{userToken.Id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    orders = JsonConvert.DeserializeObject<IEnumerable<OrdersVM>>(apiResponse);
                }
            }
            if (tokenExpired)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Title = "Allaia/Account/Orders";
            return View(orders);
        }
		public async Task<IActionResult> Order(int id)
		{
			bool tokenExpired;
			IEnumerable<OrderDetailVM> orders;
			using (var httpClient = new HttpClient())
			{
				using (var response = await httpClient.GetAsync($"https://localhost:7058/api/ui/Token/IsTokenExpired?token={GetTokenFromCookie()}"))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					tokenExpired = JsonConvert.DeserializeObject<bool>(apiResponse);
				}
				using (var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/Account/GetOrderDetailsByOrderId/{id}"))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					orders = JsonConvert.DeserializeObject<IEnumerable<OrderDetailVM>>(apiResponse);
				}

			}
			if (tokenExpired)
			{
				return RedirectToAction("Index", "Home");
			}

			ViewBag.Title = "Allaia/Account/Order";
			return View(orders);
		}
        public async Task<IActionResult> LogOut()
		{
			_contextAccessor.HttpContext.Response.Cookies.Delete("authToken");

			return RedirectToAction("Index", "Home");
		}
	}
}
