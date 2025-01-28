using Domain.Common;

namespace Domain.Entities
{
	public class UserCart : BaseEntity
	{
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Count { get; set; }
    }
}
