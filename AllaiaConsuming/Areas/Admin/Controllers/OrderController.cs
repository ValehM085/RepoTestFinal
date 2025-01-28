using AllaiaConsuming.Areas.Admin.Helpers.Urls;
using AllaiaConsuming.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
	[Area("Admin")]
	public class OrderController : Controller
	{
		public async Task<IActionResult> Index()
		{
			IEnumerable<OrdersVM> productList = new List<OrdersVM>();
			using (var httpClient = new HttpClient())
			{
				using (var response = await httpClient.GetAsync(AdminUrl.GetAllOrders))
				{
					string apiResponse = await response.Content.ReadAsStringAsync();
					productList = JsonConvert.DeserializeObject<IEnumerable<OrdersVM>>(apiResponse);
				}

			}
			return View(productList);
		}
		public async Task<IActionResult> Detail(int id)
		{
			IEnumerable<OrderDetailVM> orderDetails;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.GetOrderDetailsByOrderId}/{id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    orderDetails = JsonConvert.DeserializeObject<IEnumerable<OrderDetailVM>>(apiResponse);
                }
            }
            return View(orderDetails);
        }
        public async Task<IActionResult> Edit(int id)
        {
            IEnumerable<OrderDetailVM> orderDetails;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{AdminUrl.GetOrderDetailsByOrderId}/{id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    orderDetails = JsonConvert.DeserializeObject<IEnumerable<OrderDetailVM>>(apiResponse);
                }
            }
            return View(orderDetails);
        }
    }
}
