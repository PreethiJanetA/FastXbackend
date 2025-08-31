namespace FastxWebApi.Models.DTOs
{
    public class CancelSeatsDTO
    {
        public int BookingId { get; set; }
        public List<int>? SeatIds { get; set; }
    }
}
