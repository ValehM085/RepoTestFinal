using Service.Helpers.DTOs.Setting;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
	public interface ISettingService
	{
		Task<DataOperationResponse> CreateAsync(SettingCreateDto setting);
		Task<DataOperationResponse> DeleteAsync(int id);
		Task<DataOperationResponse> EditAsync(int id, SettingEditDto setting);
		Task<IEnumerable<SettingDto>> GetAllAsync();
		Task<SettingDto> GetByIdAsync(int id);
	}
}
