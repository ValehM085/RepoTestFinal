namespace AllaiaConsuming.ViewModels
{
    public class ProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SKU { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string BrandName { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public string DiscountExpireDate { get; set; }

        public IEnumerable<ProductReviewVM> ProductReviews { get; set; }
        public IEnumerable<string> Images { get; set; }
        public IEnumerable<SizeVM> Sizes { get; set; }
        public IEnumerable<TagVM> Tags { get; set; }
        public IEnumerable<ColorVM> Colors { get; set; }
        public IEnumerable<ColorVM> ColorsList { get; set; }
        public IEnumerable<SizeVM> SizesList { get; set; }
        public IEnumerable<TagVM> TagsList { get; set; }
        public IEnumerable<CategoryVM> Categories { get; set; }
        public IEnumerable<BrandVM> Brands { get; set; }
		public DateTime CreatedDate { get; set; }
	}
}
