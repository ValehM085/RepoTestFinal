namespace Service.Helpers.DTOs.Size
{
    public class SizeDto
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public IEnumerable<string> Products { get; set; }
    }
}
