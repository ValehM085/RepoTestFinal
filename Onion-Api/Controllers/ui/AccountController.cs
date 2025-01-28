using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Account;
using Service.Services.Interfaces;

namespace AllaiaAPI.Controllers.ui
{
	public class AccountController : BaseController
	{
		private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
			_accountService = accountService;
        }
        [HttpGet]
		public async Task<IActionResult> EmailConfirm([FromQuery] string userId, [FromQuery] string token)
		{
			var result = await _accountService.EmailConfirm(userId, token);

			if (result.Success)
			{
				return BadRequest(result);
			}

			return Ok(result);
		}
		[HttpPost]
		public async Task<IActionResult> SignUp([FromForm] SignUpDto request)
		{
			return Ok(await _accountService.SignUpAsync(request));
		}
		[HttpPost]
		public async Task<IActionResult> SignIn([FromForm] SignInDto request)
		{
			return Ok(await _accountService.SignInAsync(request));
		}

		[HttpPost]
		public async Task<IActionResult> AddProductToBasket([FromBody] AddCartDto request)
		{
			var result = await _accountService.AddToCartAsync(request);

			return Ok(result);
		}

	}
}
