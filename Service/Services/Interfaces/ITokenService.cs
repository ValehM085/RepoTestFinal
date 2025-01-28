namespace Service.Services.Interfaces
{
	public interface ITokenService
	{
		public bool IsTokenExpired(string token);
	}
}
