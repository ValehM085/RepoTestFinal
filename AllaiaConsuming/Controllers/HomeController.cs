using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.Controllers
{
	public class HomeController : Controller
	{
        public async Task<IActionResult> Index()
        {
            HomeVM home = new HomeVM();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.ProductGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    home.Products = JsonConvert.DeserializeObject<IEnumerable<ProductVM>>(apiResponse);
                }
                using (var response = await httpClient.GetAsync(AdminUrl.BigSliderGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    home.BigSliders = JsonConvert.DeserializeObject<IEnumerable<BigSliderVM>>(apiResponse);
                }
                using (var response = await httpClient.GetAsync("https://localhost:7058/api/admin/Product/GetTopSellingProducts"))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					home.TopSellingProducts = JsonConvert.DeserializeObject<IEnumerable<ProductVM>>(apiResponse);
				}

			}
			ViewBag.Title = "Allaia/Home";

			return View(home);
        }
    }
}
