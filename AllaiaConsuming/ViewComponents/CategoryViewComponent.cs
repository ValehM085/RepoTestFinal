using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.ViewComponents
{
    public class CategoryViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<CategoryVM> categories;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.CategoryGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    categories = JsonConvert.DeserializeObject<IEnumerable<CategoryVM>>(apiResponse);
                }

            }
            return View(categories);
        }
    }
}
