
namespace AllaiaConsuming.Areas.Admin.ViewModels
{
	public class OrderDetailVM
	{
		public int OrderId { get; set; }
        public string Status { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
		public IEnumerable<string> Images { get; set; }
		public int Count { get; set; }
		public double Price { get; set; }
		public double Discount { get; set; }
		public double SubTotal { get; set; }
		public double Total { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }
    }
}
