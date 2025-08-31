namespace FastxWebApi.Models
{
    public class BusRoute
    {
        public int RouteId { get; set; }
        public int BusId { get; set; }
        public Bus? Bus { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public DateTime DepartureTime { get; set; }= DateTime.Now;
        public DateTime ArrivalTime { get; set; } = DateTime.Now;
        public decimal Fare { get; set; }
        public ICollection<Seat>? Seats { get; set; }
        public ICollection<Booking>? Bookings { get; set; }

    }
}
