using Service.Helpers.DTOs.Category;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<DataOperationResponse> CreateAsync(CategoryCreateDto category);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<DataOperationResponse> EditAsync(int id, CategoryEditDto category);
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto> GetByIdAsync(int id);
    }
}
