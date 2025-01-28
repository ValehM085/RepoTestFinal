using AllaiaConsuming.Areas.Admin.Helpers.Responses;
using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Runtime.CompilerServices;
using System.Text;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ColorController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<ColorVM> colorList;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.ColorGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    colorList = JsonConvert.DeserializeObject<IEnumerable<ColorVM>>(apiResponse);
                }
            }
            return View(colorList);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            ColorVM color;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.ColorGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    color = JsonConvert.DeserializeObject<ColorVM>(apiResponse);
                }
            }
            return View(color);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            ColorVM color;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.ColorGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    color = JsonConvert.DeserializeObject<ColorVM>(apiResponse);
                }
            }
            return View(color);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ColorVM request)
        {
            DataOperationResponse editResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PutAsync($"{AdminUrl.ColorEdit}/{id}", content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    editResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                }
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ColorVM { });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ColorVM request)
        {
            DataOperationResponse createResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PostAsync(AdminUrl.ColorCreate, content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    createResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                }
            }
            return RedirectToAction("Index");
        }
    }
}
