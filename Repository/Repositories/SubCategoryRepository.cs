using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class SubCategoryRepository : BaseRepository<SubCategory>, ISubCategoryRepository
    {
        private readonly AppDbContext _context;
        public SubCategoryRepository(AppDbContext context) : base(context)
        {
            _context = context;   
        }

        public async Task<bool> CheckCategoryByIdAsync(int categoryId)
        {
            var findCategory = await _context.Categories.FindAsync(categoryId);
            if (findCategory == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return true;
        }

        public async Task<bool> CheckCategoryByNameAsync(string categoryName)
        {
            var findCategory = await _context.Categories.FirstOrDefaultAsync(x=>x.Name.ToLower().Trim() == categoryName.ToLower().Trim());
            if (findCategory == null) return false;

            return true;
        }

        public async Task<bool> CheckProducts(int subCategoryId)
        {
            var category = await _context.SubCategories.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == subCategoryId) ??
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if (category.Products.Count == 0) return false;

            return true;
        }

        public async Task<bool> CheckSubCategoryInCategoryAsync(int categoryId, string subCategoryName)
        {
            var findCategory = await _context.Categories.Include(x=>x.SubCategories).FirstOrDefaultAsync(x=>x.Id == categoryId);
            if (findCategory == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            var hasSubCategory = findCategory.SubCategories.FirstOrDefault(x => x.Name.ToLower().Trim() == subCategoryName.ToLower().Trim());

            if (hasSubCategory != null) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);

            return false;
        }

        public async Task<IEnumerable<SubCategory>> GetAllByCategoryIdAsync(int categoryId)
        {
            var findSubCategories = await _context.SubCategories.Include(x=>x.Category).Where(x=>x.Category.Id == categoryId).ToListAsync();

            return findSubCategories;
        }
    }
}
