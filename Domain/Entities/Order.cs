using Domain.Common;

namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        public string OrderNo { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public ICollection<OrderDetails> OrderDetails { get; set; }
        public string Status { get; set; } = "Created";
        public double InvoiceTotal { get; set; }
    }
}
