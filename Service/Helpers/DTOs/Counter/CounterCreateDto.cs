namespace Service.Helpers.DTOs.Counter
{
    public class CounterCreateDto
    {
        public string Name { get; set; }
        public string AddStart { get; set; }
        public string AddEnd { get; set; } = null;
        public long CounterValue { get; set; }
        public int Step { get; set; }
    }
}
