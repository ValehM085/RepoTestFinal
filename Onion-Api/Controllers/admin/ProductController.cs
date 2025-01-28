using Microsoft.AspNetCore.Mvc;
using Onion_Api.Controllers.Admin;
using Repository.Helpers;
using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Product;
using Service.Services.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace AllaiaAPI.Controllers.Admin
{
    public class ProductController : BaseController
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProductCreateDto request)
        {
            var result = await _service.CreateAsync(request);

            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] ProductEditDto request)
        {
            var result = await _service.EditAsync(id, request);

            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await _service.DeleteAsync(id);

            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _service.GetByIdAsync(id);

            return Ok(result);
        }
        [HttpGet("{brandId}")]

        public async Task<IActionResult> GetProductsByBrandId([FromRoute] int brandId)
        {
            return Ok(await _service.GetProductsByBrandIdAsync(brandId));
        }
        [HttpPost]
        public async Task<IActionResult> FilterProducts([FromBody] Filter filterProperties)
        {
            return Ok(await _service.FilterProductsAsync(filterProperties));
        }
        [HttpDelete("{imageName}")]
        public async Task<IActionResult> DeleteImageByName(string imageName)
        {
            return Ok(await _service.DeleteImageByNameAsync(imageName));
        }
        [HttpGet]
        public async Task<IActionResult> SearchProducts([FromQuery] string searchText)
        {
            return Ok(await _service.SearchProductsAsync(searchText));
        }
        [HttpGet]
        public async Task<IActionResult> GetTopSellingProducts()
        {
            return Ok(await _service.GetTopSellingProductsAsync());
        }
        [HttpGet]
        public async Task<IActionResult> GetTopDiscountedProduct()
        {
            return Ok(await _service.GetTopDiscountedProduct());
        }
    }
}
