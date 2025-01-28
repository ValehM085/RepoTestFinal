using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.ViewComponents
{
    public class HeaderContactViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<SettingVM> settings;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync("https://localhost:7058/api/admin/Setting/GetAll"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    settings = JsonConvert.DeserializeObject<IEnumerable<SettingVM>>(apiResponse);
                }

            }
            return View(settings);
        }
    }
}
