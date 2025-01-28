using Domain.Common;

namespace Domain.Entities
{
    public class ProductColor : BaseEntity
    {
        public Product Product { get; set; }
        public int ProductId { get; set; }
        public Color Color { get; set; }
        public int ColorId { get; set; }
    }
}
