namespace Service.Helpers.DTOs.ProductReview
{
	public class ProductReviewCreateDto
	{
        public int ProductId { get; set; }
        public string AppUserId { get; set; }
        public string Text { get; set; }
        public int Star { get; set; }
    }
}
