using AutoMapper;
using FastxWebApi.Context;
using FastxWebApi.Exceptions;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.Extensions.Logging;

namespace FastxWebApi.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IPaymentRepository paymentRepository, IBookingRepository bookingRepository, IMapper mapper, ApplicationDbContext context, ILogger<PaymentService> logger)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
            _context = context;
            _logger = logger;
        }

        // Updated for pagination
        public async Task<PaginatedResponeDto<PaymentDisplayDTO>> GetAllPayments(PaginationRequestDto paginationRequest)
        {
            try
            {
                _logger.LogInformation("Fetching all payments with pagination. Page: {PageNumber}, Size: {PageSize}", paginationRequest.PageNumber, paginationRequest.PageSize);
                var (payments, totalCount) = await _paymentRepository.GetAllPaymentsWithCount(paginationRequest);
                if (payments == null || !payments.Any())
                {
                    _logger.LogWarning("No payments found in the collection on page {PageNumber}.", paginationRequest.PageNumber);
                    throw new NoEntriessInCollectionException();
                }
                var paymentDtos = _mapper.Map<IEnumerable<PaymentDisplayDTO>>(payments);
                var paginatedResponse = new PaginatedResponeDto<PaymentDisplayDTO>
                {
                    Items = paymentDtos,
                    TotalCount = totalCount,
                    PageNumber = paginationRequest.PageNumber,
                    PageSize = paginationRequest.PageSize
                };
                _logger.LogInformation("Successfully retrieved all payments for page {PageNumber}.", paginationRequest.PageNumber);
                return paginatedResponse;
            }
            catch (NoEntriessInCollectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all payments.");
                throw new Exception("Error getting all payments", ex);
            }
        }

        public async Task<PaymentDisplayDTO> GetPaymentByBookingId(int bookingId)
        {
            try
            {
                _logger.LogInformation("Fetching payment for BookingId: {BookingId}", bookingId);
                var payment = await _paymentRepository.GetPaymentByBookingId(bookingId);
                if (payment == null)
                {
                    _logger.LogWarning("Payment for BookingId {BookingId} not found.", bookingId);
                    throw new NoSuchEntityException();
                }
                _logger.LogInformation("Successfully retrieved payment for BookingId: {BookingId}", bookingId);
                return _mapper.Map<PaymentDisplayDTO>(payment);
            }
            catch (NoSuchEntityException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting payment for BookingId: {BookingId}", bookingId);
                throw new Exception("Error getting Payment by booking id", ex);
            }
        }

        // Updated for pagination
        public async Task<PaginatedResponeDto<PaymentDisplayDTO>> GetPaymentsByUserId(int userId, PaginationRequestDto paginationRequest)
        {
            try
            {
                _logger.LogInformation("Fetching payments for UserId: {UserId} with pagination. Page: {PageNumber}, Size: {PageSize}", userId, paginationRequest.PageNumber, paginationRequest.PageSize);
                var (payments, totalCount) = await _paymentRepository.GetPaymentsByUserIdWithCount(userId, paginationRequest);
                if (payments == null || !payments.Any())
                {
                    _logger.LogWarning("No payments found for UserId: {UserId} on page {PageNumber}.", userId, paginationRequest.PageNumber);
                    throw new NoEntriessInCollectionException();
                }
                var paymentDtos = _mapper.Map<IEnumerable<PaymentDisplayDTO>>(payments);
                var paginatedResponse = new PaginatedResponeDto<PaymentDisplayDTO>
                {
                    Items = paymentDtos,
                    TotalCount = totalCount,
                    PageNumber = paginationRequest.PageNumber,
                    PageSize = paginationRequest.PageSize
                };
                _logger.LogInformation("Successfully retrieved payments for UserId: {UserId} on page {PageNumber}", userId, paginationRequest.PageNumber);
                return paginatedResponse;
            }
            catch (NoEntriessInCollectionException)
            {
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An error occurred while getting payments for UserId: {UserId}", userId);
                throw new Exception("Error getting Payments by user", e);
            }
        }

        public async Task<string> ProcessPayment(PaymentDTO paymentDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _logger.LogInformation("Attempting to process payment for BookingId: {BookingId}", paymentDTO.BookingId);
                var booking = await _bookingRepository.GetById(paymentDTO.BookingId);
                if (booking == null)
                {
                    _logger.LogWarning("Payment failed: BookingId {BookingId} not found.", paymentDTO.BookingId);
                    throw new NoSuchEntityException();
                }

                if (booking.Status == "Booked")
                {
                    _logger.LogWarning("Payment already processed for BookingId: {BookingId}.", paymentDTO.BookingId);
                    return "Payment already processed for this booking.";
                }

                var payment = _mapper.Map<Payment>(paymentDTO);
                booking.Status = "Completed";
                payment.PaymentStatus = "Completed";
                await _bookingRepository.Update(booking.BookingId, booking);
                var addedPayment = await _paymentRepository.Add(payment);

                if (addedPayment == null)
                {
                    _logger.LogError("Payment failed: Database operation returned null.");
                    throw new Exception("Failed to process payment.");
                }
                await transaction.CommitAsync();
                _logger.LogInformation("Payment for BookingId {BookingId} processed successfully. PaymentId: {PaymentId}", paymentDTO.BookingId, addedPayment.PaymentId);
                return $"Payment for BookingId {paymentDTO.BookingId} processed successfully.";
            }
            catch (NoSuchEntityException)
            {
                await transaction.RollbackAsync();
                throw;
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                _logger.LogError(e, "An error occurred while processing payment for BookingId: {BookingId}", paymentDTO.BookingId);
                throw new Exception("error processing payments", e);
            }
        }
    }
}