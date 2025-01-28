using Microsoft.AspNetCore.Mvc;
using Onion_Api.Controllers.Admin;
using Service.Helpers.DTOs.Brand;
using Service.Helpers.DTOs.Color;
using Service.Services.Interfaces;

namespace AllaiaAPI.Controllers.admin
{
    public class ExcelController : BaseController
    {
        private readonly IExcelTransferService _service;

        public ExcelController(IExcelTransferService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> TransferBrands([FromForm] BrandTransferDto brand)
        {
            await _service.ImportBrandsFromExcelAsync(brand.file);
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> TransferColors([FromForm] ColorTransferDto color)
        {
            await _service.ImportColorsFromExcelAsync(color.file);
            return Ok();
        }
    }
}
