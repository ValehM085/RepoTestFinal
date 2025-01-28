namespace AllaiaConsuming.ViewModels
{
	public class CategoryVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<string> SubCategories { get; set; }
    }
}
