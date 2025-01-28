using Domain.Entities;
using Service.Helpers.DTOs.Account;
using Service.Helpers.DTOs.Product;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
	public interface IAccountService
	{
		Task<SignUpResponse> SignUpAsync(SignUpDto user);
		Task<SignInResponse> SignInAsync(SignInDto user);
		Task<bool> AddRoleAsync(string userId, string roleId);
		Task<EmailConfirmationResponse> SendEmail(string email, string subject);
		Task<EmailConfirmationResponse> EmailConfirm(string userId, string token);
		Task<bool> CreateRolesAsync();
		Task<DataOperationResponse> AddToCartAsync(AddCartDto addCart);
		Task<double> GetCartTotal(string userId);
		Task<IEnumerable<ProductDto>> GetProducts(string userId);
		Task<int> GetProductCountByUserIdAsync(string userId, int productId);
		Task UpdateCartAsync(string userId, int productId, int count);
		Task DeleteCartAsync(string userId, int productId);
		Task CompleteCartAsync(string userId);
		Task<IEnumerable<OrderDto>> GetAllOrdersByUserIdAsync(string userId);
		Task<IEnumerable<OrderDetailDto>> GetOrderDetailsByOrderIdAsync(int OrderId);
		Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
		Task ChangeOrderStatusAsync(int orderId, string status);

	}
}
