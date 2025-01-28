namespace Service.Helpers.Responses
{
	public class EmailConfirmationResponse
	{
		public bool Success { get; set; }
		public IEnumerable<string> Messages { get; set; }
	}
}
