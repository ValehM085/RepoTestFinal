using AllaiaConsuming.Areas.Admin.Helpers.Responses;
using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Protocol;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<ProductVM> productList = new List<ProductVM>();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.ProductGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productList = JsonConvert.DeserializeObject<IEnumerable<ProductVM>>(apiResponse);
                    if (productList == null || !productList.Any())
                    {
                       return RedirectToAction("Create","Product");
                    }
                }

                using (var response = await httpClient.GetAsync(AdminUrl.CategoryGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var categories = JsonConvert.DeserializeObject<IEnumerable<CategoryVM>>(apiResponse);

                    foreach (var product in productList)
                    {
                        product.Categories = categories; 
                    }
                }

                using (var response = await httpClient.GetAsync(AdminUrl.BrandGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var brands = JsonConvert.DeserializeObject<IEnumerable<BrandVM>>(apiResponse);

                    foreach (var product in productList)
                    {
                        product.Brands = brands;
                    }
                }

                using (var response = await httpClient.GetAsync(AdminUrl.TagGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var tags = JsonConvert.DeserializeObject<IEnumerable<TagVM>>(apiResponse);

                    foreach (var product in productList)
                    {
                        product.TagsList = tags;
                    }
                }

                using (var response = await httpClient.GetAsync(AdminUrl.SizeGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var sizes = JsonConvert.DeserializeObject<IEnumerable<SizeVM>>(apiResponse);

                    foreach (var product in productList)
                    {
                        product.SizesList = sizes;
                    }
                }
                using (var response = await httpClient.GetAsync(AdminUrl.ColorGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var colors = JsonConvert.DeserializeObject<IEnumerable<ColorVM>>(apiResponse);

                    foreach (var product in productList)
                    {
                        product.ColorsList = colors;
                    }
                }

            }
            return View(productList);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ProductCreateVM productList = new ProductCreateVM();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.CategoryGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productList.Categories = JsonConvert.DeserializeObject<IEnumerable<CategoryVM>>(apiResponse);
                }

                using (var response = await httpClient.GetAsync(AdminUrl.BrandGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productList.Brands = JsonConvert.DeserializeObject<IEnumerable<BrandVM>>(apiResponse);
                }

                using (var response = await httpClient.GetAsync(AdminUrl.SizeGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productList.Sizes = JsonConvert.DeserializeObject<IEnumerable<SizeVM>>(apiResponse);
                }

                using (var response = await httpClient.GetAsync(AdminUrl.TagGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productList.Tags = JsonConvert.DeserializeObject<IEnumerable<TagVM>>(apiResponse);
                }
                using (var response = await httpClient.GetAsync(AdminUrl.ColorGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productList.Colors = JsonConvert.DeserializeObject<IEnumerable<ColorVM>>(apiResponse);
                }
            }
            return View(productList);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            ProductVM product = null;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.ProductGetById}/{id}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product = JsonConvert.DeserializeObject<ProductVM>(apiResponse);
                    }
                }
            }
            if (product == null) return RedirectToAction("Index", "Error");
            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            ProductEditVM product = new ProductEditVM();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.ProductGetById}/{id}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product = JsonConvert.DeserializeObject<ProductEditVM>(apiResponse);
                    }
                }
                using (var response = await httpClient.GetAsync($"{AdminUrl.CategoryGetAll}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product.CategoriesList = JsonConvert.DeserializeObject<IEnumerable<CategoryVM>>(apiResponse);
                    }
                }
                using (var response = await httpClient.GetAsync($"{AdminUrl.BrandGetAll}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product.BrandsList = JsonConvert.DeserializeObject<IEnumerable<BrandVM>>(apiResponse);
                    }
                }
                using (var response = await httpClient.GetAsync($"{AdminUrl.TagGetAll}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product.TagsList = JsonConvert.DeserializeObject<IEnumerable<TagVM>>(apiResponse);
                    }
                }
                using (var response = await httpClient.GetAsync($"{AdminUrl.SizeGetAll}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product.SizesList = JsonConvert.DeserializeObject<IEnumerable<SizeVM>>(apiResponse);
                    }
                }
                using (var response = await httpClient.GetAsync($"{AdminUrl.ColorGetAll}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product.ColorsList = JsonConvert.DeserializeObject<IEnumerable<ColorVM>>(apiResponse);
                    }
                }
            }
            if (product == null) return RedirectToAction("Index", "Error");
            return View(product);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            ProductVM product = new ProductVM();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.ProductGetById}/{id}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        product = JsonConvert.DeserializeObject<ProductVM>(apiResponse);
                    }
                }
                if (product == null) return RedirectToAction("Index", "Error");
                using (var response = await httpClient.DeleteAsync($"{AdminUrl.ProductDelete}/{id}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        DataOperationResponse deleteResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                        if (deleteResponse.Success)
                        {
                            return RedirectToAction("Index", "Product");
                        }
                    }
                }
            }
            return RedirectToAction("Index", "Error");
        }
        
    }
}
