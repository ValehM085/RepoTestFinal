using Service.Helpers.DTOs.Brand;
using Service.Helpers.DTOs.Color;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface IColorService
    {
        Task<DataOperationResponse> CreateAsync(ColorCreateDto color);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<DataOperationResponse> EditAsync(int id, ColorEditDto color);
        Task<IEnumerable<ColorDto>> GetAllAsync();
        Task<ColorDto> GetByIdAsync(int id);
    }
}
