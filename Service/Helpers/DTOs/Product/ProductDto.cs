using Service.Helpers.DTOs.Color;
using Service.Helpers.DTOs.Size;
using Service.Helpers.DTOs.Tag;

namespace Service.Helpers.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SKU { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
		public string DiscountExpireDate { get; set; }

        public IEnumerable<string> Images { get; set; }
        public IEnumerable<SizeDto> Sizes { get; set; }
        public IEnumerable<TagDto> Tags { get; set; }
        public IEnumerable<ColorDto> Colors { get; set; }
		public DateTime CreatedDate { get; set; }
	}
}
