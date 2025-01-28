using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Repository.Helpers;
using System.Text;

public class ShopController : Controller
{
	public async Task<IActionResult> Index()
	{
		ShopVM shop = new ShopVM();
		using (var httpClient = new HttpClient())
		{
			using (var response = await httpClient.GetAsync(AdminUrl.ProductGetAll))
			{
				string apiResponse = await response.Content.ReadAsStringAsync();
				shop.Products = JsonConvert.DeserializeObject<IEnumerable<ProductVM>>(apiResponse);
			}
		}
		ViewBag.Title = "Allaia/Shop";

		return View(shop);
	}
    [HttpGet("shop/filter")]
    public async Task<IActionResult> Filter(
    string category,
    string brand,
    string size,
    string tag,
    string color,
    double minprice,
    double maxprice,
    double mindiscount,
    double maxdiscount)
    {
        ShopVM shop = new ShopVM();

        Filter filter = new Filter
        {
            Categories = !string.IsNullOrEmpty(category) ? category.Split(',').Select(c => c.Trim()) : null,
            Brands = !string.IsNullOrEmpty(brand) ? brand.Split(',').Select(b => b.Trim()) : null,
            Sizes = !string.IsNullOrEmpty(size) ? size.Split(',').Select(s => s.Trim()) : null,
            Colors = !string.IsNullOrEmpty(color) ? color.Split(',').Select(c => c.Trim()) : null,
            Tags = !string.IsNullOrEmpty(tag) ? tag.Split(',').Select(t => t.Trim()) : null,
            minPrice = minprice > 0 ? minprice : 0,
            maxPrice = maxprice > 0 ? maxprice : double.MaxValue,
            minDiscount = mindiscount > 0 ? mindiscount : 0,
            maxDiscount = maxdiscount > 0 ? maxdiscount : double.MaxValue
        };
        shop.filters = filter;

        using (var httpClient = new HttpClient())
        {
            string jsonFilter = JsonConvert.SerializeObject(filter);
            StringContent content = new StringContent(jsonFilter, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("https://localhost:7058/api/admin/Product/FilterProducts", content);

            if (response.IsSuccessStatusCode)
            {
                string apiResponse = await response.Content.ReadAsStringAsync();
                shop.Products = JsonConvert.DeserializeObject<IEnumerable<ProductVM>>(apiResponse);
            }
            else
            {
                ModelState.AddModelError("", "Failed.");
            }
        }

        ViewBag.Title = "Allaia/Shop";
        return View(shop);
    }
    [HttpGet("shop/search")]
    public async Task<IActionResult> Search(string searchText)
    {
		ShopVM shop = new ShopVM();

		using (var httpClient = new HttpClient())
		{

			var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/Product/SearchProducts?searchText={searchText}");

			if (response.IsSuccessStatusCode)
			{
				string apiResponse = await response.Content.ReadAsStringAsync();
				shop.Products = JsonConvert.DeserializeObject<IEnumerable<ProductVM>>(apiResponse);
			}
			else
			{
				ModelState.AddModelError("", "Failed.");
			}
		}

		ViewBag.Title = "Allaia/Shop";
		return View(shop);
	}
}



