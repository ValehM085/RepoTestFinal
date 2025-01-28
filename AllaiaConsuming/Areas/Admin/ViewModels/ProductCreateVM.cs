namespace AllaiaConsuming.Areas.Admin.ViewModels
{
    public class ProductCreateVM
    {
        public IEnumerable<CategoryVM> Categories { get; set; }
        public IEnumerable<BrandVM> Brands { get; set; }
        public IEnumerable<SizeVM> Sizes { get; set; }
        public IEnumerable<ColorVM> Colors { get; set; }
        public IEnumerable<TagVM> Tags { get; set; }
    }
}
