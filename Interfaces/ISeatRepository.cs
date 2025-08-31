using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface ISeatRepository
    {
        Task<IEnumerable<Seat>> GetSeatsByRoute(int routeId);

        Task<(IEnumerable<Seat> seats, int totalCount)> GetPaginatedSeatsByRoute(int routeId, PaginationRequestDto paginationRequest);
    }
}