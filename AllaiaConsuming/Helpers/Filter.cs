namespace Repository.Helpers
{
    public class Filter
    {
        public IEnumerable<string> Categories { get; set; }
        public IEnumerable<string> SubCategories { get; set; }
        public IEnumerable<string> Brands { get; set; }
        public IEnumerable<string> Sizes { get; set; }
        public IEnumerable<string> Colors { get; set; }
        public double minPrice { get; set; }
        public double maxPrice { get; set; }
        public double minDiscount { get; set; }
        public double maxDiscount { get; set; }
        public IEnumerable<string> Tags { get; set; }
    }
}
