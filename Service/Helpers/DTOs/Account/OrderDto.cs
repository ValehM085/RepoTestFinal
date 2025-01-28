namespace Service.Helpers.DTOs.Account
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNo { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }
        public double InvoiceTotal { get; set; }
    }
}
