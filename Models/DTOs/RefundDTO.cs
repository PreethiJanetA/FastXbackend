namespace FastxWebApi.Models.DTOs
{
    public class RefundDTO
    {
        public int RefundId { get; set; }

        public int BookingId { get; set; }
        public DateTime? RefundDate { get; set; }

        public decimal RefundAmount { get; set; }
        public string? Status { get; set; }

        public int? ProcessedBy { get; set; }

        //public BookingDTO? Booking { get; set; } // Optional - if you want booking info included
        //public UserDTO? ProcessedByUser { get; set; } // Optional - details of the user who processed
    }
}
