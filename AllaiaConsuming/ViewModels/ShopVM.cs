using Repository.Helpers;

namespace AllaiaConsuming.ViewModels
{
	public class ShopVM
	{
		public IEnumerable<ProductVM> Products { get; set; }
		public Filter filters { get; set; }
	}
}
