using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
	public interface IProductReviewRepository : IBaseRepository<ProductReview>
	{
		Task<IEnumerable<ProductReview>> GetProductReviewsAsync(int productId);
		Task ConfirmProductReviewAsync(int id);
		Task DeclineProductReviewAsync(int id);
	}
}
