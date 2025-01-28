using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Helpers;
using Repository.Repositories.Interfaces;
using System.Text.RegularExpressions;

namespace Repository.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

		public async Task<string> AddExpireDiscountDateAsync(int productId,string expireDate)
		{
			var findProduct = await _context.Products.FindAsync(productId)
                ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            findProduct.DiscountExpireDate = expireDate;
            return "Success";
		}

		public async Task<string> DeleteImageByNameAsync(string imageName)
        {
            var productImage = await _context.ProductImages.FirstOrDefaultAsync(x=>x.Image == imageName);
            if (productImage == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            var productImages = await _context.ProductImages.Where(x=>x.ProductId == productImage.ProductId).ToListAsync();

            if(productImages.Count() == 1)
            {
                return "Count Error";           
            }

            _context.Remove(productImage);
            await _context.SaveChangesAsync();
            return "Success";
        }

        public async Task<IEnumerable<Product>> FilterProductsAsync(Filter filterProperties)
        {
            var query = _context.Products
                                .Include(x => x.Category)
                                .Include(x => x.SubCategory)
                                .Include(x => x.Brand)
                                .Include(x => x.ProductImages)
                                .Include(x => x.ProductSizes)
                                .ThenInclude(x => x.Size)
                                .Include(x => x.ProductTags)
                                .ThenInclude(x => x.Tag)
                                .Include(x=>x.ProductColors)
                                .ThenInclude(x=>x.Color)
                                .AsQueryable();

            if (filterProperties.Categories != null && filterProperties.Categories.Any())
            {
                query = query.Where(p => filterProperties.Categories.Any(c => c == p.Category.Name));
            }

            if (filterProperties.SubCategories != null && filterProperties.SubCategories.Any())
            {
                query = query.Where(p => filterProperties.SubCategories.Any(sc => sc == p.SubCategory.Name));
            }

            if (filterProperties.Brands != null && filterProperties.Brands.Any())
            {
                query = query.Where(p => filterProperties.Brands.Any(b => b == p.Brand.Name));
            }

            if (filterProperties.Sizes != null && filterProperties.Sizes.Any())
            {
                query = query.Where(p => p.ProductSizes.Any(ps => filterProperties.Sizes.Any(s => s == ps.Size.Value)));
            }

            if (filterProperties.Colors != null && filterProperties.Colors.Any())
            {
                query = query.Where(p => p.ProductColors.Any(ps => filterProperties.Colors.Any(s => s == ps.Color.Name)));
            }

            if (filterProperties.minPrice > 0)
            {
                query = query.Where(p => p.Price >= filterProperties.minPrice);
            }

            if (filterProperties.maxPrice > 0)
            {
                query = query.Where(p => p.Price <= filterProperties.maxPrice);
            }

            if (filterProperties.minDiscount > 0)
            {
                query = query.Where(p => p.Discount >= filterProperties.minDiscount);
            }

            if (filterProperties.maxDiscount > 0)
            {
                query = query.Where(p => p.Discount <= filterProperties.maxDiscount);
            }

            if (filterProperties.Tags != null && filterProperties.Tags.Any())
            {
                query = query.Where(p => p.ProductTags.Any(pt => filterProperties.Tags.Any(t => t == pt.Tag.Name)));
            }
            var result = await query.ToListAsync();
            return result;
        }


        public async Task<IEnumerable<Product>> GetProductsByBrandIdAsync(int? brandId)
        {
            if (brandId is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            var products = await _context.Products.Include(x => x.Category)
                                                              .Include(x => x.SubCategory)
                                                              .Include(x => x.Brand)
                                                              .Include(x => x.ProductImages)
                                                              .Include(x => x.ProductSizes)
                                                              .ThenInclude(x => x.Size)
                                                              .Include(x => x.ProductTags)
                                                              .ThenInclude(x => x.Tag)
                                                              .Include(x => x.ProductColors)
                                                              .ThenInclude(x => x.Color)
                                                              .Where(x => x.BrandId == brandId)
                                                              .ToListAsync();
            return products;
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int? categoryId)
        {
            if (categoryId is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            var products = await _context.Products.Include(x => x.Category)
                                                              .Include(x => x.SubCategory)
                                                              .Include(x => x.Brand)
                                                              .Include(x => x.ProductImages)
                                                              .Include(x => x.ProductSizes)
                                                              .ThenInclude(x => x.Size)
                                                              .Include(x => x.ProductTags)
                                                              .ThenInclude(x => x.Tag)
                                                              .Include(x => x.ProductColors)
                                                              .ThenInclude(x => x.Color)
                                                              .Where(x => x.CategoryId == categoryId)
                                                              .ToListAsync();
            return products;
        }

        public async Task<Product> GetTopDiscountedProduct()
        {
            var product = await _context.Products
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .Include(x => x.Brand)
                .Include(x => x.ProductImages)
                .Include(x => x.ProductSizes)
                .ThenInclude(x => x.Size)
                .Include(x => x.ProductTags)
                .ThenInclude(x => x.Tag)
                .Include(x => x.ProductColors)
                .ThenInclude(x => x.Color)
                .OrderByDescending(p => p.Discount)
                .FirstOrDefaultAsync();

            if (product == null)
                throw new NotFoundException("No product with a discount was found.");

            return product;
        }


        public async Task<IEnumerable<Product>> GetTopSellingProductsAsync()
		{
			var topProducts = await _context.OrderDetails
		                                    .GroupBy(od => od.ProductId)
		                                    .Select(group => new
		                                    {
			                                    ProductId = group.Key,
			                                    TotalSold = group.Sum(od => od.Count)
		                                    })
		                                    .OrderByDescending(x => x.TotalSold)
		                                    .Take(6)
		                                    .ToListAsync();

			var productIds = topProducts.Select(x => x.ProductId).ToList();

			var products = await _context.Products
				.Include(x => x.Category)
				.Include(x => x.SubCategory)
				.Include(x => x.Brand)
				.Include(x => x.ProductImages)
				.Include(x => x.ProductSizes)
				.ThenInclude(x => x.Size)
				.Include(x => x.ProductTags)
				.ThenInclude(x => x.Tag)
				.Include(x => x.ProductColors)
				.ThenInclude(x => x.Color)
				.Where(p => productIds.Contains(p.Id))
				.ToListAsync();

			return products;
		}

		public async Task<IEnumerable<Product>> SearchProductsAsync(string searchText)
		{
            return await _context.Products
                                .Include(x => x.Category)
                                .Include(x => x.SubCategory)
                                .Include(x => x.Brand)
                                .Include(x => x.ProductImages)
                                .Include(x => x.ProductSizes)
                                .ThenInclude(x => x.Size)
                                .Include(x => x.ProductTags)
                                .ThenInclude(x => x.Tag)
                                .Include(x => x.ProductColors)
                                .ThenInclude(x => x.Color)
                                .Where(x => x.Name.ToLower().Trim().Contains(searchText.ToLower().Trim()))
                                .ToListAsync();
		}
	}
}
