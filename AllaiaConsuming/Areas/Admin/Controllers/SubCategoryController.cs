using AllaiaConsuming.Areas.Admin.Helpers.Responses;
using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SubCategoryController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<SubCategoryVM> subCategoryList;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.SubCategoryGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    subCategoryList = JsonConvert.DeserializeObject<IEnumerable<SubCategoryVM>>(apiResponse);
                }
            }
            return View(subCategoryList);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            SubCategoryVM subCategory;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.SubCategoryGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    subCategory = JsonConvert.DeserializeObject<SubCategoryVM>(apiResponse);
                }
            }
            return View(subCategory);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            SubCategoryEditVM subCategory;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.SubCategoryGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    subCategory = JsonConvert.DeserializeObject<SubCategoryEditVM>(apiResponse);
                }

                using (var response = await httpClient.GetAsync($"{AdminUrl.CategoryGetAll}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    subCategory.Categories = JsonConvert.DeserializeObject<IEnumerable<CategoryVM>>(apiResponse);
                }

            }
            return View(subCategory);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SubCategoryEditVM request)
        {
            DataOperationResponse editResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PutAsync($"{AdminUrl.SubCategoryEdit}/{id}", content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    editResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                }
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            SubCategoryCreateVM subCategory = new SubCategoryCreateVM();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.CategoryGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    subCategory.Categories = JsonConvert.DeserializeObject<IEnumerable<CategoryVM>>(apiResponse);
                }
            }
            return View(subCategory);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubCategoryCreateVM request)
        {
            DataOperationResponse createResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PostAsync(AdminUrl.SubCategoryCreate, content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    createResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                }
            }
            return RedirectToAction("Index");
        }
    }
}
