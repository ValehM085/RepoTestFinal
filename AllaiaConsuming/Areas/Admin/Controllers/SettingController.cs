using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
	[Area("Admin")]
	public class SettingController : Controller
	{
		public async Task<IActionResult> Index()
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
		public async Task<IActionResult> Edit(int id)
		{
            SettingVM setting;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"https://localhost:7058/api/admin/Setting/GetById/{id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    setting = JsonConvert.DeserializeObject<SettingVM>(apiResponse);
                }
            }
            return View(setting);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, SettingVM request)
        {
            using (var httpClient = new HttpClient())
            {
                var updatedRequest = new
                {
                    request.Key,
                    request.Value,
                };

                var json = JsonConvert.SerializeObject(updatedRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PutAsync($"https://localhost:7058/api/admin/Setting/Update/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(request);
                }
            }
        }
    }
}
