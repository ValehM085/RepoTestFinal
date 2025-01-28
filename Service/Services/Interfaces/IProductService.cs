using Repository.Helpers;
using Service.Helpers.DTOs.Product;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface IProductService
    {
        Task<DataOperationResponse> CreateAsync(ProductCreateDto product);
        Task<DataOperationResponse> EditAsync(int id, ProductEditDto product);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> GetByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetProductsByBrandIdAsync(int brandId);
        Task<IEnumerable<ProductDto>> FilterProductsAsync(Filter filterProperties);
        Task<DataOperationResponse> DeleteImageByNameAsync(string imageName);
        Task<DataOperationResponse> AddExpireDiscountDateAsync(int productId, string expireDate);
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchText);
        Task<IEnumerable<ProductDto>> GetTopSellingProductsAsync();
        Task<ProductDto> GetTopDiscountedProduct();


    }
}
