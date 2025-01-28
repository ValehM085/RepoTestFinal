using Service.Helpers.DTOs.ProductReview;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
	public interface IProductReviewService
	{
		Task<DataOperationResponse> CreateAsync(ProductReviewCreateDto review);
		Task<IEnumerable<ProductReviewDto>> GetProductReviewsAsync(int productId);
		Task<IEnumerable<ProductReviewDto>> GetAllReviews();
		Task ConfirmProductReviewAsync(int id);
		Task DeclineProductReviewAsync(int id);
	}
}
