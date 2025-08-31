using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IRefundRepository : IRepository<int, Refund>
    {
        Task<IEnumerable<Refund>> GetPendingRefunds();
        Task<Refund> GetRefundByBookingId(int bookingId);
        Task<IEnumerable<Refund>> GetRefundsByUserId(int userId);

        // New pagination methods
        Task<(IEnumerable<Refund>, int)> GetAllRefundsWithCount(PaginationRequestDto paginationRequest);
        Task<(IEnumerable<Refund>, int)> GetPendingRefundsWithCount(PaginationRequestDto paginationRequest);
        Task<(IEnumerable<Refund>, int)> GetRefundsByUserIdWithCount(int userId, PaginationRequestDto paginationRequest);






    }
}
