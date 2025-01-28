using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Order> ChangeOrderStatusAsync(int orderId, string status)
        {
            var findOrder = await _context.Orders
                .Include(x=>x.OrderDetails)
                .ThenInclude(x=>x.Product)
                .Include(x=>x.AppUser)
                .FirstOrDefaultAsync(x=>x.Id == orderId);
            findOrder.Status = status;
            _context.Orders.Update(findOrder);
            await _context.SaveChangesAsync();
            return findOrder;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
		{
			return await _context.Orders
                .Include(x=>x.OrderDetails)
                .ThenInclude(x=>x.Product)
                .Include(x=>x.AppUser)
                .ToListAsync();
		}

		public async Task<IEnumerable<Order>> GetAllOrdersByUserIdAsync(string userId)
        {
            return await _context.Orders
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
                .Include(x => x.AppUser)
                .Where(x => x.AppUserId == userId)
                .ToListAsync() ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
        }

		public async Task<IEnumerable<OrderDetails>> GetOrderDetailsByOrderIdAsync(int OrderId)
		{
            return await _context.OrderDetails
                .Include(x=>x.Product)
                .ThenInclude(x=>x.ProductImages)
                .Include(x=>x.Order)
                .ThenInclude(x=>x.AppUser)
                .Where(x => x.OrderId == OrderId)
                .ToListAsync();
		}
	}
}
