namespace Service.Helpers.DTOs.Counter
{
    public class CounterDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AddStart { get; set; }
        public string AddEnd { get; set; }
        public long CounterValue { get; set; }
        public int Step { get; set; }
    }
}
