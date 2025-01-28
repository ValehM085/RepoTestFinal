using Service.Helpers.DTOs.Size;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface ISizeService
    {
        Task<DataOperationResponse> CreateAsync(SizeCreateDto size);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<DataOperationResponse> EditAsync(int id, SizeEditDto size);
        Task<IEnumerable<SizeDto>> GetAllAsync();
        Task<SizeDto> GetByIdAsync(int id);
    }
}
