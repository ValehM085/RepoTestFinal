using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class SizeRepository : BaseRepository<Size>, ISizeRepository
    {
        private readonly AppDbContext _context;
        public SizeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<bool> CheckProducts(int sizeId)
        {
            var size = await _context.Sizes.Include(x => x.ProductSizes).FirstOrDefaultAsync(x => x.Id == sizeId) ??
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if (size.ProductSizes.Count == 0) return false;

            return true;
        }
    }
}
