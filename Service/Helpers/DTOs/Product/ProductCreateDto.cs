using Microsoft.AspNetCore.Http;

namespace Service.Helpers.DTOs.Product
{
    public class ProductCreateDto
    {
        public string SKU { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int BrandId { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
		public string DiscountExpireDate { get; set; }
		public IEnumerable<int> SizeIds { get; set; }
        public IEnumerable<int> TagIds { get; set; }
        public IEnumerable<int> ColorIds { get; set; }
        public IEnumerable<IFormFile> Images { get; set; }
    }
}
