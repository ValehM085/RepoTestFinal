using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<IEnumerable<Order>> GetAllOrdersByUserIdAsync(string userId);
        Task<IEnumerable<OrderDetails>> GetOrderDetailsByOrderIdAsync(int OrderId);
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order> ChangeOrderStatusAsync(int orderId,string status);
    }
}
