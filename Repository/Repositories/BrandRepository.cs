using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class BrandRepository : BaseRepository<Brand>, IBrandRepository
    {
        private readonly AppDbContext _context;
        public BrandRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> CheckProducts(int brandId)
        {
            var brand = await _context.Brands.Include(x=>x.Products).FirstOrDefaultAsync(x=>x.Id == brandId) ??
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if (brand.Products.Count == 0) return false;

            return true;
        }
    }
}
