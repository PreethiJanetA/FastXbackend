using FastxWebApi.Exceptions;
using FastxWebApi.Filter;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FastxWebApi.Controllers
{
    [Route("api/[controller]")]
    [CustomExceptionFilter]
    [EnableCors("DefaultCORS")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpPost("processPayment")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> ProcessPayment(PaymentDTO paymentDTO)
        {
            try
            {
                var result = await _paymentService.ProcessPayment(paymentDTO);
                return Ok(result);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Payment processing failed: Booking not found.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while processing payment.");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAllPayments")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<ActionResult<PaginatedResponeDto<PaymentDisplayDTO>>> GetAllPayments([FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var payments = await _paymentService.GetAllPayments(paginationRequest);
                return Ok(payments);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No payments found.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while fetching all payments.");
                return StatusCode(500, "An error occurred while getting all payments.");
            }
        }

        [HttpGet("GetPaymentByBookingId/{bookingId}")]
        [Authorize(Roles = "Admin,Bus Operator,User")]
        public async Task<ActionResult<PaymentDisplayDTO>> GetPaymentByBookingId(int bookingId)
        {
            try
            {
                var payment = await _paymentService.GetPaymentByBookingId(bookingId);
                return Ok(payment);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Payment for BookingId {BookingId} not found.", bookingId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting payment by BookingId {BookingId}.", bookingId);
                return StatusCode(500, "An error occurred while getting the payment.");
            }
        }

        [HttpGet("GetPaymentsByUserId/{userId}")]
        [Authorize(Roles = "User,Admin,Bus Operator")]
        public async Task<ActionResult<PaginatedResponeDto<PaymentDisplayDTO>>> GetPaymentsByUserId(int userId, [FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var payments = await _paymentService.GetPaymentsByUserId(userId, paginationRequest);
                return Ok(payments);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No payments found for UserId {UserId}.", userId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting payments for UserId {UserId}.", userId);
                return StatusCode(500, "An error occurred while getting the payments.");
            }
        }
    }
}
