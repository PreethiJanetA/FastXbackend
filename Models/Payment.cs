namespace FastxWebApi.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
        public string PaymentMethod { get; set; }=String.Empty;
        public int UserId { get; set; }
    }
}
