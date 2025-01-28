using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Onion_Api.Controllers.Admin;
using Service.Helpers.DTOs.ProductReview;
using Service.Services.Interfaces;

namespace AllaiaAPI.Controllers.admin
{
    public class ProductReviewController : BaseController
    {
        private readonly IProductReviewService _service;

        public ProductReviewController(IProductReviewService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProductReviewCreateDto request)
        {
            var result = await _service.CreateAsync(request);

            return Ok(result);
        }
        [HttpGet("{productId}")]
        public async Task<IActionResult> GetProductReviews([FromRoute] int productId)
        {
            var result = await _service.GetProductReviewsAsync(productId);

            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            var result = await _service.GetAllReviews();

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> ConfirmProductReview([FromRoute] int id)
        {
           await _service.ConfirmProductReviewAsync(id);

           return Ok();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> DeclineProductReview([FromRoute] int id)
        {
            await _service.DeclineProductReviewAsync(id);

            return Ok();
        }
    }
}
