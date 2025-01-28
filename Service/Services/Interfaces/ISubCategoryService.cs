using Service.Helpers.DTOs.SubCategory;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface ISubCategoryService
    {
        Task<DataOperationResponse> CreateAsync(SubCategoryCreateDto subCategory);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<DataOperationResponse> EditAsync(int id, SubCategoryEditDto subCategory);
        Task<IEnumerable<SubCategoryDto>> GetAllAsync();
        Task<SubCategoryDto> GetByIdAsync(int id);
        Task<IEnumerable<SubCategoryDto>> GetAllByCategoryIdAsync(int categoryId);
    }
}
