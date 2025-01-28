using AllaiaConsuming.Areas.Admin.Helpers.Responses;
using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System.Text;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<BrandVM> brandList;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.BrandGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    brandList = JsonConvert.DeserializeObject<IEnumerable<BrandVM>>(apiResponse);
                }
            }
            return View(brandList);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return RedirectToAction("Index","Error");
            BrandVM brand;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.BrandGetById}/{id}"))
                {
                    if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    brand = JsonConvert.DeserializeObject<BrandVM>(apiResponse);
                }
            }
            return View(brand);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            BrandVM brand;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.BrandGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    brand = JsonConvert.DeserializeObject<BrandVM>(apiResponse);
                }
            }
            return View(brand);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,BrandVM request)
        {
            DataOperationResponse editResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PutAsync($"{AdminUrl.BrandEdit}/{id}", content))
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
            return View(new BrandVM { });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BrandVM request)
        {
            DataOperationResponse createResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PostAsync(AdminUrl.BrandCreate, content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    createResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                }
            }
            return RedirectToAction("Index");
        }

    }
}
