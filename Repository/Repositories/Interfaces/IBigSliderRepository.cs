using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
	public interface IBigSliderRepository : IBaseRepository<BigSlider>
	{
		Task<int> CountAsync();
	}
}
