namespace AllaiaConsuming.Areas.Admin.ViewModels
{
    public class CounterVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AddStart { get; set; }
        public string AddEnd { get; set; }
        public long CounterValue { get; set; }
        public int Step { get; set; }
    }
}
