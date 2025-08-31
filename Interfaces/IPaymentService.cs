using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IPaymentService
    {
        public Task<string> ProcessPayment(PaymentDTO paymentDTO);

        Task<PaginatedResponeDto<PaymentDisplayDTO>> GetAllPayments(PaginationRequestDto paginationRequest);
        Task<PaginatedResponeDto<PaymentDisplayDTO>> GetPaymentsByUserId(int userId, PaginationRequestDto paginationRequest);
        public Task<PaymentDisplayDTO> GetPaymentByBookingId(int bookingId);



    }
}
