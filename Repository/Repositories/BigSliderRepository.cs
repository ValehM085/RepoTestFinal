using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
	public class BigSliderRepository : BaseRepository<BigSlider>, IBigSliderRepository
	{
		private readonly AppDbContext _context;
		public BigSliderRepository(AppDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<int> CountAsync()
		{
			return await _context.BigSliders.CountAsync();
		}
	}
}
