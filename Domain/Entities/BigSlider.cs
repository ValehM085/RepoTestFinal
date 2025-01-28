using Domain.Common;

namespace Domain.Entities
{
	public class BigSlider : BaseEntity 
	{
        public string Title { get; set; }
        public string Description { get; set; }
        public Category Category { get; set; }
        public int CategoryId { get; set; }
        public string Image { get; set; }
    }
}
