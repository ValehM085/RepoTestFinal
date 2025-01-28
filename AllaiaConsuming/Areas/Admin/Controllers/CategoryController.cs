using AllaiaConsuming.Areas.Admin.Helpers.Responses;
using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryVM> categoryList;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.CategoryGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    categoryList = JsonConvert.DeserializeObject<IEnumerable<CategoryVM>>(apiResponse);
                }
            }
            return View(categoryList);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            CategoryVM category;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.CategoryGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    category = JsonConvert.DeserializeObject<CategoryVM>(apiResponse);
                }
            }
            return View(category);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            CategoryVM category;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.CategoryGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    category = JsonConvert.DeserializeObject<CategoryVM>(apiResponse);
                }
            }
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryVM request)
        {
            DataOperationResponse editResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PutAsync($"{AdminUrl.CategoryEdit}/{id}", content))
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
            return View(new CategoryVM { });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryVM request)
        {
            DataOperationResponse createResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PostAsync(AdminUrl.CategoryCreate, content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    createResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                }
            }
            return RedirectToAction("Index");
        }
    }
}
