using Domain.Common;

namespace Domain.Entities
{
    public class Counter : BaseEntity
    {
        public string Name { get; set; }
        public string AddStart { get; set; }
        public string? AddEnd { get; set; } = null;
        public long CounterValue { get; set; }
        public int Step { get; set; }
    }
}
