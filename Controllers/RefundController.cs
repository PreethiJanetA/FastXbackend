using FastxWebApi.Exceptions;
using FastxWebApi.Interfaces;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace FastxWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("DefaultCORS")]
    public class RefundController : ControllerBase
    {
        private readonly IRefundService _refundService;
        private readonly ILogger<RefundController> _logger;

        public RefundController(IRefundService refundService, ILogger<RefundController> logger)
        {
            _refundService = refundService;
            _logger = logger;
        }

        [HttpPut("approve/{refundId}")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<IActionResult> ApproveRefund(int refundId)
        {
            try
            {
                var processedByUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var result = await _refundService.ApproveRefund(refundId, processedByUserId);
                return Ok(result);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Refund approval failed: RefundId {RefundId} not found.", refundId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while approving refund with ID: {RefundId}.", refundId);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<ActionResult<PaginatedResponeDto<RefundDTO>>> GetAllRefunds([FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var refunds = await _refundService.GetAllRefunds(paginationRequest);
                return Ok(refunds);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No refunds found in the database.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all refunds.");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetpendingRefunds")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<ActionResult<PaginatedResponeDto<RefundDTO>>> GetPendingRefunds([FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var pendingRefunds = await _refundService.GetPendingRefunds(paginationRequest);
                return Ok(pendingRefunds);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No pending refunds found in the database.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting pending refunds.");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetRefundBybookingId/{bookingId}")]
        [Authorize(Roles = "Admin,User,Bus Operator")]
        public async Task<ActionResult<RefundDTO>> GetRefundByBookingId(int bookingId)
        {
            try
            {
                var refund = await _refundService.GetRefundByBookingId(bookingId);
                return Ok(refund);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Refund for BookingId {BookingId} not found.", bookingId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting refund for BookingId: {BookingId}.", bookingId);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetRefundsByUserId/{userId}")]
        [Authorize(Roles = "Admin,User,Bus Operator")]
        public async Task<ActionResult<PaginatedResponeDto<RefundDTO>>> GetRefundsByUserId(int userId, [FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var userClaimId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                // Ensure a user can only request their own refunds unless they are an Admin
                if (role == "User" && userClaimId != userId)
                {
                    return Forbid();
                }

                var refunds = await _refundService.GetRefundsByUserId(userId, paginationRequest);
                return Ok(refunds);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No refunds found for UserId: {UserId}.", userId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting refunds for UserId: {UserId}.", userId);
                return StatusCode(500, ex.Message);
            }
        }
    }
}
