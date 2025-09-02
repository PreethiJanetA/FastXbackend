namespace FastxWebApi.Models.DTOs
{
    public class RouteDTO
    {
        public int RouteId { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public DateTime TravelDate { get; set; }
        public decimal Fare { get; set; }

        public int BusId { get; set; }

        public string? BusName { get; set; }
        public string? BusType { get; set; }
        public int TotalSeats { get; set; }
        public string? Amenities { get; set; }


    }
}
