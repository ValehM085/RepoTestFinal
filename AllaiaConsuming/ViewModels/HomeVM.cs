namespace AllaiaConsuming.ViewModels
{
	public class HomeVM
    {
        public IEnumerable<ProductVM> TopSellingProducts { get; set; }
        public IEnumerable<ProductVM> Products { get; set; }
        public IEnumerable<BigSliderVM> BigSliders { get; set; }
    }
}
