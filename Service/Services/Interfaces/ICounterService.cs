using Service.Helpers.DTOs.Counter;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface ICounterService
    {
        Task<DataOperationResponse> CreateAsync(CounterCreateDto counter);
        Task<DataOperationResponse> DeleteAsync(int id);
        Task<DataOperationResponse> EditAsync(int id, CounterEditDto counter);
        Task<IEnumerable<CounterDto>> GetAllAsync();
        Task<CounterDto> GetByIdAsync(int id);
    }
}
