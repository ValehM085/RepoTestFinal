using Domain.Common;

namespace Domain.Entities
{
    public class OrderDetails : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Count { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public double SubTotal { get; set; }
        public double Total { get; set; }

    }
}
