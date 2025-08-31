using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IPaymentRepository : IRepository<int, Payment>
    {
        Task<Payment> GetPaymentByBookingId(int bookingId);
        Task<(IEnumerable<Payment>, int)> GetAllPaymentsWithCount(PaginationRequestDto paginationRequest);
        Task<(IEnumerable<Payment>, int)> GetPaymentsByUserIdWithCount(int userId, PaginationRequestDto paginationRequest);





    }
}
