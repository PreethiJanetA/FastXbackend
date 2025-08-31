namespace FastxWebApi.Models.DTOs
{
    public class BusDTO
    {
        public int BusId { get; set; }               // Required for update
        public string? BusName { get; set; }
        public string? BusNumber { get; set; }
        public string? BusType { get; set; }
        public int TotalSeats { get; set; }
        public string? Amenities { get; set; }
        public int BusOperatorId { get; set; }
        public bool IsAvailable { get; set; }
    }
}
