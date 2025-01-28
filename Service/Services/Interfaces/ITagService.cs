using Service.Helpers.DTOs.Tag;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface ITagService
    {
        Task<DataOperationResponse> CreateAsync(TagCreateDto tag);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<DataOperationResponse> EditAsync(int id, TagEditDto tag);
        Task<IEnumerable<TagDto>> GetAllAsync();
        Task<TagDto> GetByIdAsync(int id);
    }
}
