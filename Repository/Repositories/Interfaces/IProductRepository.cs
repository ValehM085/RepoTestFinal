using Domain.Entities;
using Repository.Helpers;

namespace Repository.Repositories.Interfaces
{
	public interface IProductRepository : IBaseRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsByBrandIdAsync(int? brandId);
        Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int? categoryId);
        Task<IEnumerable<Product>> FilterProductsAsync(Filter filterProperties);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchText);
        Task<string> AddExpireDiscountDateAsync(int productId,string expireDate);
        Task<string> DeleteImageByNameAsync(string imageName);
        Task<IEnumerable<Product>> GetTopSellingProductsAsync();
        Task<Product> GetTopDiscountedProduct();


    }
}
