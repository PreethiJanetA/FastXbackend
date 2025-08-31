using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IBookingRepository : IRepository<int, Booking>
    {
        public Task<IEnumerable<object>> GetSeatsByBookingId(int bookingId, int userId);
        Task<(IEnumerable<Booking> bookings, int totalCount)> GetAllBookingsWithCount(PaginationRequestDto paginationRequest);
        Task<(IEnumerable<Booking> bookings, int totalCount)> GetBookingsByBusIdWithCount(int BusId, PaginationRequestDto paginationRequest);
        Task<(IEnumerable<Booking> bookings, int totalCount)> GetBookingsByUserIdWithCount(int UserId, PaginationRequestDto paginationRequest);

    }
}
