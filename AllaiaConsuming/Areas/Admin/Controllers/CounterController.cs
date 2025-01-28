using AllaiaConsuming.Areas.Admin.Helpers.Responses;
using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CounterController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CounterVM> counterList;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(AdminUrl.CounterGetAll))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    counterList = JsonConvert.DeserializeObject<IEnumerable<CounterVM>>(apiResponse);
                }
            }
            return View(counterList);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            CounterVM counter;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.CounterGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    counter = JsonConvert.DeserializeObject<CounterVM>(apiResponse);
                }
            }
            return View(counter);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Error");
            CounterVM counter;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.CounterGetById}/{id}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return RedirectToAction("Index", "Error");
                    }
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    counter = JsonConvert.DeserializeObject<CounterVM>(apiResponse);
                }
            }
            return View(counter);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CounterVM request)
        {
            DataOperationResponse editResponse;
            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PutAsync($"{AdminUrl.CounterEdit}/{id}", content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    editResponse = JsonConvert.DeserializeObject<DataOperationResponse>(apiResponse);
                }
            }
            return RedirectToAction("Index");
        }
    }

}
