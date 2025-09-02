using FastxWebApi.Models;
using FastxWebApi.Context;
using FastxWebApi.Interfaces;
using FastxWebApi.Models.DTOs;


namespace FastxWebApi.Interfaces
{
    public interface IBookingService
    {
        public Task<string> BookTicket(BookingRequestDTO bookingRequestDTO);

        public Task<string> CancelBooking(int id);

        public Task<string> CancelSelectedSeats(CancelSeatsDTO dto);
        public Task<BookingResponseDTO> GetBookingById(int id);
        public Task<IEnumerable<object>> GetSeatsByBookingId(int BookingId, int UserId);

        public Task<PaginatedResponeDto<BookingResponseDTO>> GetAllBookings(PaginationRequestDto paginationRequest);
        public Task<PaginatedResponeDto<BookingResponseDTO>> GetBookingsByBusId(int BusId, PaginationRequestDto paginationRequest);
        public Task<PaginatedResponeDto<BookingResponseDTO>> GetBookingsByUser(int UserId, PaginationRequestDto paginationRequest);

    }
}

