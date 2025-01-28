namespace Service.Helpers.DTOs.Counter
{
    public class CounterEditDto
    {
        public string Name { get; set; }
        public string AddStart { get; set; }
        public string AddEnd { get; set; }
        public long CounterValue { get; set; }
        public int Step { get; set; }
    }
}
