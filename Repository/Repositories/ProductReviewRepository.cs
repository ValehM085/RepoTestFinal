using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
	public class ProductReviewRepository : BaseRepository<ProductReview>, IProductReviewRepository
	{
		private readonly AppDbContext _context;
		public ProductReviewRepository(AppDbContext context) : base(context)
		{
			_context = context;
		}

        public async Task ConfirmProductReviewAsync(int id)
        {
            var findData = await _context.ProductReviews.FindAsync(id);

			findData.Confirm = true;

			await _context.SaveChangesAsync();
        }

        public async Task DeclineProductReviewAsync(int id)
        {
            var findData = await _context.ProductReviews.FindAsync(id);

            findData.Confirm = false;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProductReview>> GetProductReviewsAsync(int productId)
		{
			return await _context.ProductReviews
				.Include(x=>x.Product)
				.Include(x=>x.AppUser)
				.Where(x=>x.ProductId == productId).ToListAsync();
		}
	}
}
