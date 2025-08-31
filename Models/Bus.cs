namespace FastxWebApi.Models
{
    public class Bus
    {
        public int BusId { get; set; }
        public string? BusName { get; set; }
        public string? BusNumber { get; set; }
        public string? BusType { get; set; }
        public int TotalSeats { get; set; }
        public string? Amenities { get; set; }
        public ICollection<BusRoute>? Routes { get; set; }
        public ICollection<Seat>? Seats { get; set; }
        public int? BusOperatorId { get; set; }  // FK to User
        public User? BusOperator { get; set; }   // Navigation
        public bool IsAvailable { get; set; }
    }
}
