namespace Service.Helpers.DTOs.Tag
{
    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<string> Products { get; set; }
    }
}
