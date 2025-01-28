using Microsoft.AspNetCore.Mvc;

namespace AllaiaConsuming.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExcelTransferController : Controller
    {
        [HttpGet]
        public IActionResult Brand()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Color()
        {
            return View();
        }

    }
}
