using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface ISeatService
    {
        Task<List<SeatDTO>> BookSeats(int routeId, int count);
        Task<PaginatedResponeDto<SeatDTO>> GetSeatsByRoute(int routeId, PaginationRequestDto paginationRequest);
    }
}