using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
    public interface ISubCategoryRepository : IBaseRepository<SubCategory>
    {
        Task<bool> CheckCategoryByIdAsync(int categoryId);
        Task<bool> CheckCategoryByNameAsync(string categoryName);
        Task<bool> CheckSubCategoryInCategoryAsync(int categoryId,string subCategoryName);
        Task<bool> CheckProducts(int subCategoryId);
        Task<IEnumerable<SubCategory>> GetAllByCategoryIdAsync(int categoryId);

    }
}
