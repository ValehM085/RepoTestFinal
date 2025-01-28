using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
	public class BigSliderController : Controller
	{
		public async Task<IActionResult> Index()
		{
			IEnumerable<BigSliderVM> bigSliderList;
			using (var httpClient = new HttpClient())
			{
				using (var response = await httpClient.GetAsync(AdminUrl.BigSliderGetAll))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					bigSliderList = JsonConvert.DeserializeObject<IEnumerable<BigSliderVM>>(apiResponse);
				}
			}
			return View(bigSliderList);
		}
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            BigSliderVM bigSlider;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.BigSliderGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    bigSlider = JsonConvert.DeserializeObject<BigSliderVM>(apiResponse);
                }
            }
            return View(bigSlider);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            BigSliderVM bigSlider;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.BigSliderGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    bigSlider = JsonConvert.DeserializeObject<BigSliderVM>(apiResponse);
                }
            }
            return View(bigSlider);
        }
    }
}
