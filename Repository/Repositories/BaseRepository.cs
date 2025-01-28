using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using System.Linq.Expressions;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id)
                                          ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            _dbSet.Remove(entity);

            await _context.SaveChangesAsync();

        }

        public async Task EditAsync(T entity)
        {
            _dbSet.Update(entity);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            if (typeof(T) == typeof(Category))
            {
                return(IEnumerable<T>) await _context.Categories.Include(x=>x.SubCategories)
                                                                .Include(x=>x.Products)
                                                                .ToListAsync();
            }
            if (typeof(T) == typeof(SubCategory))
            {
                return (IEnumerable<T>)await _context.SubCategories.Include(x => x.Category)
                                                                .ToListAsync();
            }
			if (typeof(T) == typeof(BigSlider))
			{
				return (IEnumerable<T>)await _context.BigSliders.Include(x => x.Category)
																.ToListAsync();
			}
			if (typeof(T) == typeof(Product))
            {
                return (IEnumerable<T>)await _context.Products.Include(x => x.Category)
                                                              .Include(x => x.SubCategory)
                                                              .Include(x => x.Brand)
                                                              .Include(x=>x.ProductImages)
                                                              .Include(x=>x.ProductSizes)
                                                              .ThenInclude(x=>x.Size)
                                                              .Include(x=>x.ProductTags)
                                                              .ThenInclude(x=>x.Tag)
                                                              .Include(x => x.ProductColors)
                                                              .ThenInclude(x => x.Color)
                                                            .ToListAsync();
            }
			if (typeof(T) == typeof(ProductReview))
			{
				return (IEnumerable<T>)await _context.ProductReviews.Include(x=>x.Product)
                                                                    .Include(x=>x.AppUser)
															.ToListAsync();
			}


			return await _dbSet.ToListAsync();
        }

        public async Task<T> GetWithIncludesAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate)
                   ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
        }


        public async Task<IEnumerable<T>> GetAllWithExpression(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }


        public async Task<T> GetByIdAsync(int id)
        {
            if (typeof(T) == typeof(Product))
            {
                var product = await _context.Products.Include(x => x.Category)
                                                     .Include(x => x.SubCategory)
                                                     .Include(x => x.Brand)
                                                     .Include(x => x.ProductImages)
                                                     .Include(x => x.ProductSizes)
                                                     .ThenInclude(x => x.Size)
                                                     .Include(x => x.ProductTags)
                                                     .ThenInclude(x => x.Tag)
                                                     .Include(x => x.ProductColors)
                                                     .ThenInclude(x => x.Color)
                                                     .Include(x=>x.ProductReviews)
                    .FirstOrDefaultAsync(entity => entity.Id == id)
                               ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
                var result = product;
                return (T)(object)product;
            }
            if(typeof(T) == typeof(Brand))
            {
                var brand = await _context.Brands.Include(x => x.Products)
                    .FirstOrDefaultAsync(entity => entity.Id == id)
                               ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage); ;
                return (T)(object)brand;
            }
			if (typeof(T) == typeof(BigSlider))
			{
				var category = await _context.BigSliders.Include(x => x.Category)
					.FirstOrDefaultAsync(entity => entity.Id == id)
							   ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage); ;
				return (T)(object)category;
			}
			if (typeof(T) == typeof(SubCategory))
            {
                var subCategory = await _context.SubCategories.Include(x => x.Category)
                    .FirstOrDefaultAsync(entity => entity.Id == id)
                               ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage); ;
                return (T)(object)subCategory;
            }

            return await _dbSet.FirstOrDefaultAsync(entity => entity.Id == id)
                   ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);

        }

        public async Task<T> GetWithExpression(Expression<Func<T, bool>> predicate)
        {
            var entity = await _dbSet.FirstOrDefaultAsync(predicate);
            return entity ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
        }

        public async Task<bool> CheckDataWithExpression(Expression<Func<T, bool>> predicate)
        {
            var entity = await _dbSet.FirstOrDefaultAsync(predicate);
            if (entity == null) return false;
            
            return true;
        }
    }
}
