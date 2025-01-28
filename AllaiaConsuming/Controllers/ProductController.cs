using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.Controllers
{
	public class ProductController : Controller
	{
		private readonly IHttpContextAccessor _contextAccessor;
		public ProductController(IHttpContextAccessor contextAccessor)
		{
			_contextAccessor = contextAccessor;
		}
		public string GetTokenFromCookie()
		{
			var token = _contextAccessor.HttpContext.Request.Cookies["authToken"];
			if (string.IsNullOrEmpty(token)) return null;

			return token;
		}
		public async Task<IActionResult> Index(int id)
		{
			ProductVM product = new ProductVM();
			using (var httpClient = new HttpClient())
			{
				using (var response = await httpClient.GetAsync($"{AdminUrl.ProductGetById}/{id}"))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					product = JsonConvert.DeserializeObject<ProductVM>(apiResponse);
				}
                using (var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/ProductReview/GetProductReviews/{id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    product.ProductReviews = JsonConvert.DeserializeObject<IEnumerable<ProductReviewVM>>(apiResponse);
                }
            }
			double averageStars = product.ProductReviews != null && product.ProductReviews.Any(r => r.Confirm)
	? product.ProductReviews.Where(r => r.Confirm).Average(r => r.Star)
	: 0;

			ViewBag.AverageStars = averageStars;
			ViewBag.Title = $"Allaia/{product.Name}";
			return View(product);
		}
		public async Task<IActionResult> LeaveReview(int id)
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


			ViewBag.Title = "Allaia/Product/Leave Review";
			return View();
		}
	}
}
