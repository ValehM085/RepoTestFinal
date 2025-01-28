using Domain.Common;

namespace Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string SKU { get; set; }
        public int? CategoryId { get; set; }
        public Category Category { get; set; }
        public int? SubCategoryId { get; set; }
        public SubCategory SubCategory { get; set; }
        public int? BrandId { get; set; }
        public Brand Brand { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; } = 0;
        public string DiscountExpireDate { get; set; }
        public ICollection<ProductImages> ProductImages { get; set; }
        public ICollection<ProductSize> ProductSizes { get; set; }
        public ICollection<ProductTag> ProductTags { get; set; }
        public ICollection<ProductColor> ProductColors { get; set; }
        public ICollection<ProductReview> ProductReviews { get; set; }
    }
}
