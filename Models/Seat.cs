namespace FastxWebApi.Models
{
    public class Seat
    {
        public int SeatId { get; set; }
        public string? SeatNumber { get; set; }
        public int RouteId { get; set; }
        public BusRoute? Route { get; set; }
        public int BusId { get; set; }
        public Bus? Bus { get; set; }
        public String Status { get; set; } = "Available"; // Default status is "Available"
        public ICollection<BookingSeat>? BookingSeats { get; set; }
        public bool IsBooked { get; set; }
    }
}
