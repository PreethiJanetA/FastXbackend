namespace FastxWebApi.Models.DTOs
{
    public class PaymentDTO
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }

        public string? PaymentStatus { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }
}
