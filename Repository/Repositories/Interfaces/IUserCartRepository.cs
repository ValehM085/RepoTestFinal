using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
	public interface IUserCartRepository : IBaseRepository<UserCart>
	{
		Task<double> GetCartTotal(string userId);
		Task<IEnumerable<Product>> GetProducts(string userId);
		Task<UserCart> GetUserCart(string userId,int productId);
		Task<int> GetProductCountByUserIdAsync(string userId,int productId);
		Task UpdateCartAsync(string userId, int productId,int count);
		Task DeleteCartAsync(string userId, int productId);
		Task<Order> CompleteCartAsync(string userId);
	}
}
