using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Onion_Api.Controllers.Admin;
using Service.Services.Interfaces;

namespace AllaiaAPI.Controllers.Admin
{
	public class AccountController : BaseController
	{
		private readonly IAccountService _accountService;

		public AccountController(IAccountService accountService)
		{
			_accountService = accountService;
		}
		[HttpGet("{UserId}")]
		public async Task<IActionResult> GetUserCartTotal([FromRoute] string UserId)
		{
			return Ok(await _accountService.GetCartTotal(UserId));
		}
		[HttpGet("{userId}/{productId}")]
		public async Task<IActionResult> GetProductCountByUserId([FromRoute] string userId, [FromRoute] int productId)
		{
			return Ok(await _accountService.GetProductCountByUserIdAsync(userId, productId));
		}
		[HttpGet("{UserId}")]
		public async Task<IActionResult> GetProductsByUserId([FromRoute] string UserId)
		{
			return Ok(await _accountService.GetProducts(UserId));
		}
		[HttpGet("{userId}/{productId}/{count}")]
		public async Task<IActionResult> UpdateCart([FromRoute] string userId, [FromRoute] int productId, [FromRoute] int count)
		{
			await _accountService.UpdateCartAsync(userId, productId, count);
			return Ok();
		}
		[HttpDelete("{userId}/{productId}")]
		public async Task<IActionResult> DeleteCart([FromRoute] string userId, [FromRoute] int productId)
		{
			await _accountService.DeleteCartAsync(userId, productId);
			return Ok();
		}
		[HttpGet("{userId}")]
		public async Task<IActionResult> CompleteCart([FromRoute] string userId)
		{
			await _accountService.CompleteCartAsync(userId);
			return Ok();
		}
		[HttpGet("{userId}")]
		public async Task<IActionResult> GetAllOrdersByUserId([FromRoute] string userId)
		{
			return Ok(await _accountService.GetAllOrdersByUserIdAsync(userId));
		}
		[HttpGet("{orderId}")]
		public async Task<IActionResult> GetOrderDetailsByOrderId([FromRoute] int orderId)
		{
			return Ok(await _accountService.GetOrderDetailsByOrderIdAsync(orderId));
		}
		[HttpGet]
		public async Task<IActionResult> GetAllOrders()
		{
			return Ok(await _accountService.GetAllOrdersAsync());
		}
		[HttpGet("{orderId}")]
		public async Task<IActionResult> ChangeOrderStatus([FromRoute] int orderId,[FromQuery] string status)
		{
			await _accountService.ChangeOrderStatusAsync(orderId, status);
            return Ok();
		}

	}
}
