namespace FastxWebApi.Models.DTOs
{
    public class BookingRequestDTO
    {
        public int UserId { get; set; }
        public int RouteId { get; set; }
        public List<string> SeatNumbers { get; set; }
    }

}
