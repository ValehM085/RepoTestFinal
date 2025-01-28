namespace AllaiaConsuming.Areas.Admin.ViewModels
{
    public class SubCategoryCreateVM
    {
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public IEnumerable<CategoryVM> Categories { get; set; }
    }
}
