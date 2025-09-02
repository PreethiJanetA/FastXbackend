namespace FastxWebApi.Models
{
    public class Refund
    {
        public int RefundId { get; set; }
        public decimal RefundAmount { get; set; }
        public DateTime RefundDate { get; set; } = DateTime.Now;
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
        public int? ProcessedBy { get; set; }
        public User? ProcessedByUser { get; set; }
        public string? Status { get;set; }
        public int UserId { get; set; }
    }
}
