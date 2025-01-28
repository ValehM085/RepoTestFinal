using Service.Helpers.DTOs.Brand;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface IBrandService
    {
        Task<DataOperationResponse> CreateAsync(BrandCreateDto brand);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<DataOperationResponse> EditAsync(int id,BrandEditDto brand);
        Task<IEnumerable<BrandDto>> GetAllAsync();
        Task<BrandDto> GetByIdAsync(int id);
        
    }
}
