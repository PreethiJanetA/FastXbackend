namespace FastxWebApi.Models.DTOs
{
    public class RouteDTO
    {
        public int RouteId { get; set; }
        public string? Orgin { get; set; }
        public string? Destination { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public DateTime TravelDate { get; set; }
        public decimal Fare { get; set; }

        public int BusId { get; set; }


    }
}
