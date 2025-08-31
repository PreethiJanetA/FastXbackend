using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IRefundService
    {

        public Task<string> ApproveRefund(int refundId, int ProcessedByUserId);

        public Task<PaginatedResponeDto<RefundDTO>> GetAllRefunds(PaginationRequestDto paginationRequest);
        public Task<PaginatedResponeDto<RefundDTO>> GetPendingRefunds(PaginationRequestDto paginationRequest);
        public Task<RefundDTO> GetRefundByBookingId(int bookingId);
        public Task<PaginatedResponeDto<RefundDTO>> GetRefundsByUserId(int userId, PaginationRequestDto paginationRequest);





    }
}
