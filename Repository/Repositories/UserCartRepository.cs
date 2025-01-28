using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
	public class UserCartRepository : BaseRepository<UserCart>, IUserCartRepository
	{
		private readonly AppDbContext _context;
		private readonly ICounterRepository _counterRepository;
		private readonly IProductRepository _productRepository;
		public UserCartRepository(AppDbContext context,
			                      ICounterRepository counterRepository,
								  IProductRepository productRepository) : base(context)
		{
			_context = context;
			_counterRepository = counterRepository;
			_productRepository = productRepository;
		}

        public async Task<Order> CompleteCartAsync(string userId)
        {
            var findUserCarts = await _context.UserCarts.Where(x=>x.AppUserId == userId).ToListAsync();
            var Order = new Order
            {
                AppUserId = userId,
                OrderNo = await _counterRepository.GenerateOrderCodeAsync(),
                OrderDetails = new List<OrderDetails>(),
            };
            Order.AppUserId = userId;
            foreach (var userCart in findUserCarts)
            {
                var findProduct = await _productRepository.GetByIdAsync(userCart.ProductId);
				Order.OrderDetails.Add(new OrderDetails
				{
					ProductId = userCart.ProductId,
					Count = userCart.Count,
					Price = findProduct.Price,
					Discount = findProduct.Discount,
					SubTotal = findProduct.Price - (findProduct.Price * findProduct.Discount /100),
					Total = (findProduct.Price - (findProduct.Price * findProduct.Discount / 100)) * userCart.Count,
                });
				Order.InvoiceTotal += (findProduct.Price - (findProduct.Price * findProduct.Discount / 100)) * userCart.Count;
			}
			await _context.Orders.AddAsync(Order);
            foreach (var userCart in findUserCarts)
			{
				_context.UserCarts.Remove(userCart);
			}
                await _context.SaveChangesAsync();
			return Order;
        }

        public async Task DeleteCartAsync(string userId, int productId)
		{
			var findCart = await _context.UserCarts.FirstOrDefaultAsync(x=>x.AppUserId == userId && x.ProductId == productId);
			_context.Remove(findCart);
			await _context.SaveChangesAsync();
		}

		public async Task<double> GetCartTotal(string userId)
		{
			var findTotal = await _context.UserCarts
				.Include(x => x.Product)
				.Where(x => x.AppUserId == userId)
				.SumAsync(x => (x.Product.Price - (x.Product.Price * x.Product.Discount / 100)) * x.Count);

			return Math.Round(findTotal, 2);
		}

		public async Task<int> GetProductCountByUserIdAsync(string userId,int productId)
		{
			var findUserCart = await _context.UserCarts.FirstOrDefaultAsync(x=>x.AppUserId == userId && x.ProductId == productId);
			if (findUserCart == null) return 0;
			return findUserCart.Count;
		}

		public async Task<IEnumerable<Product>> GetProducts(string userId)
		{
			var findProducts = await _context.UserCarts
				.Include(x => x.Product)
				.Include(x => x.Product.ProductImages)
				.Where(x=>x.AppUserId == userId)
				.Select(x => x.Product)
				.ToListAsync();

			return findProducts;
		}

		public async Task<UserCart> GetUserCart(string userId, int productId)
		{
			var findUserCart = await _context.UserCarts.FirstOrDefaultAsync(x=>x.AppUserId == userId && x.ProductId == productId);
			if (findUserCart == null) return null;
			return findUserCart;
		}

		public async Task UpdateCartAsync(string userId, int productId, int count)
		{
			var findUserCart = await _context.UserCarts
				.FirstOrDefaultAsync(x=>x.AppUserId==userId && x.ProductId == productId)
				?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);

			findUserCart.Count = count;

			if(findUserCart.Count == 0)
			{
				_context.UserCarts.Remove(findUserCart);
				await _context.SaveChangesAsync();
			}
			else
			{
				_context.Update(findUserCart);
				await _context.SaveChangesAsync();
			}
		}
	}
}
