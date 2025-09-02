namespace FastxWebApi.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public DateTime BookingDate { get; set; }= DateTime.Now;
        public string? Status { get; set; }
        public int RouteId { get; set; }
        public BusRoute? Route { get; set; }
        public Payment? Payment { get; set; }
        public Refund? Refund { get; set; }
        public ICollection<BookingSeat>? BookingSeats { get; set; }
        public int NoOfSeats { get; set; }
        public decimal TotalFare { get; set; }
        public bool IsDeleted { get;set; }
    }

}
