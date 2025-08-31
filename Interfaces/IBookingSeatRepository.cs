using FastxWebApi.Models;

namespace FastxWebApi.Interfaces
{
    public interface IBookingSeatRepository : IRepository<int, BookingSeat>
    {
        Task<IEnumerable<BookingSeat>> GetBookedSeatsByRoute(int routeId);
        Task<IEnumerable<BookingSeat>> GetSeatsByBookingId(int bookingId);
    }
}
