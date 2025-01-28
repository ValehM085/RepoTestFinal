namespace AllaiaConsuming.ViewModels
{
    public class OrdersVM
    {
        public int Id { get; set; }
        public string OrderNo { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }
        public double InvoiceTotal { get; set; }
    }
}
