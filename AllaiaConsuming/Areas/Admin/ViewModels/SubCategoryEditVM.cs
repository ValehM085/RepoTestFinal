namespace AllaiaConsuming.Areas.Admin.ViewModels
{
    public class SubCategoryEditVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public IEnumerable<CategoryVM> Categories{ get; set; }
    }
}
