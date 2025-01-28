namespace Service.Helpers.DTOs.Category
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<string> Products { get; set; }
        public IEnumerable<string> SubCategories { get; set; }
    }
}
