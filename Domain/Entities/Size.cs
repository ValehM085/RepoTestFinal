using Domain.Common;

namespace Domain.Entities
{
    public class Size : BaseEntity
    {
        public string Value { get; set; }
        public ICollection<ProductSize> ProductSizes { get; set; }
    }
}
