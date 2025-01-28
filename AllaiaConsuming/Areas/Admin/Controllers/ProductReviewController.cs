using AllaiaConsuming.Areas.Admin.ViewModels;
using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProductReviewVM = AllaiaConsuming.Areas.Admin.ViewModels.ProductReviewVM;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
	public class ProductReviewController : Controller
	{
		public async Task<IActionResult> Index()
		{
			IEnumerable<ProductReviewVM> productReviews;
			using (var httpClient = new HttpClient())
			{
				using (var response = await httpClient.GetAsync("https://localhost:7058/api/admin/ProductReview/GetAllReviews"))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					productReviews = JsonConvert.DeserializeObject<IEnumerable<ProductReviewVM>>(apiResponse);
				}
			}
			return View(productReviews);
		}
		public async Task<IActionResult> Confirm(int id)
		{
            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/ProductReview/ConfirmProductReview/{id}");
            }
            return RedirectToAction("Index", "ProductReview");
        }

        public async Task<IActionResult> Decline(int id)
        {
            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/ProductReview/DeclineProductReview/{id}");
            }
            return RedirectToAction("Index", "ProductReview");
        }
    }
}
