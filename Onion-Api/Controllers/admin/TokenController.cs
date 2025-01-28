using AllaiaAPI.Controllers.ui;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Service.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace AllaiaAPI.Controllers.admin
{
	public class TokenController : BaseController
	{
		private readonly ITokenService _tokenService;

		public TokenController(ITokenService tokenService)
		{
			_tokenService = tokenService;
		}

		[HttpGet]
		public IActionResult IsTokenExpired([FromQuery] string token)
		{
			return Ok(_tokenService.IsTokenExpired(token));
		}

		[HttpGet("decode")]
		public IActionResult DecodeToken(string token)
		{
			var jwtHandler = new JwtSecurityTokenHandler();

			var jsonToken = jwtHandler.ReadJwtToken(token);

			var payload = jsonToken.Payload;

			var roles = jsonToken.Claims
				.Where(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
				.Select(c => c.Value)
				.ToList();

			payload["roles"] = roles;

			var json = JsonConvert.SerializeObject(payload);

			return Ok(json);
		}
	}
}
