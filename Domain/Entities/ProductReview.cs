using Domain.Common;

namespace Domain.Entities
{
	public class ProductReview : BaseEntity
	{
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string Text { get; set; }
        public int Star { get; set; }
        public bool Confirm { get; set; } = false;
    }
}
