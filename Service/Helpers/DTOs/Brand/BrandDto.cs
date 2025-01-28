using Service.Helpers.DTOs.Product;

namespace Service.Helpers.DTOs.Brand
{
    public class BrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<string> ProductNames { get; set; }
    }
}
