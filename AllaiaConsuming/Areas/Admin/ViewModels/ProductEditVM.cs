namespace AllaiaConsuming.Areas.Admin.ViewModels
{
    public class ProductEditVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public IEnumerable<string> Images { get; set; }
        public IEnumerable<SizeVM> SizesList { get; set; }
        public IEnumerable<TagVM> TagsList { get; set; }
        public IEnumerable<ColorVM> ColorsList { get; set; }
        public IEnumerable<CategoryVM> CategoriesList { get; set; }
        public IEnumerable<BrandVM> BrandsList { get; set; }
    }
}
