using Service.Helpers.DTOs.BigSlider;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
	public interface IBigSliderService
	{
		Task<DataOperationResponse> CreateAsync(BigSliderCreateDto bigSlider);
		Task<DataOperationResponse> DeleteAsync(int id);
		Task<DataOperationResponse> EditAsync(int id, BigSliderEditDto bigSlider);
		Task<IEnumerable<BigSliderDto>> GetAllAsync();
		Task<BigSliderDto> GetByIdAsync(int id);
	}
}
