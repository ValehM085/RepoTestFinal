namespace Service.Helpers.DTOs.Account
{
	public class AddCartDto
	{
        public string AppUserId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
    }
}
