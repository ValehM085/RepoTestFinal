using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.ViewComponents
{
    public class HomeTopDiscountProductViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ProductVM product;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync("https://localhost:7058/api/admin/Product/GetTopDiscountedProduct"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<ProductVM>(apiResponse);
                }

            }
            return View(product);
        }
    }
}
