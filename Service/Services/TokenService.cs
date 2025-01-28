using Microsoft.AspNetCore.Http;
using Service.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace Service.Services
{
	public class TokenService : ITokenService
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public TokenService(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public bool IsTokenExpired(string token)
		{
			if (string.IsNullOrEmpty(token)) return true;

			try
			{
				var jwtHandler = new JwtSecurityTokenHandler();
				var jwtToken = jwtHandler.ReadJwtToken(token);
				var expirationDate = jwtToken.ValidTo;

				return expirationDate < DateTime.UtcNow;
			}
			catch
			{
				return true;
			}
		}
	}
}
