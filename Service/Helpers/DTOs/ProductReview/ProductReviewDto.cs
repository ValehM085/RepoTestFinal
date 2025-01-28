namespace Service.Helpers.DTOs.ProductReview
{
	public class ProductReviewDto
	{
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string FullName { get; set; }
        public string Text { get; set; }
        public int Star { get; set; }
        public bool Confirm { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
