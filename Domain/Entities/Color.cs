using Domain.Common;

namespace Domain.Entities
{
    public class Color : BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public ICollection<ProductColor> ProductColors { get; set; }
    }
}
