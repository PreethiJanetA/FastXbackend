using FastxWebApi.Exceptions;
using FastxWebApi.Interfaces;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FastxWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("DefaultCORS")]
    public class SeatController : ControllerBase
    {
        private readonly ISeatService _seatService;
        private readonly ILogger<SeatController> _logger;

        public SeatController(ISeatService seatService, ILogger<SeatController> logger)
        {
            _seatService = seatService;
            _logger = logger;
        }

        [HttpPost("book")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> BookSeats(BookingRequestDTO requestDto)
        {
            try
            {
                var seats = await _seatService.BookSeats(requestDto.RouteId, requestDto.SeatNumbers.Count);
                return Ok(seats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while booking seats for RouteId: {RouteId}", requestDto.RouteId);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("by-route/{routeId}")]
        [Authorize(Roles = "Admin,User,Bus Operator")]
        // Update this method to handle pagination
        public async Task<ActionResult<PaginatedResponeDto<SeatDTO>>> GetSeatsByRoute(
            int routeId,
            [FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var paginatedResponse = await _seatService.GetSeatsByRoute(routeId, paginationRequest);
                return Ok(paginatedResponse);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No seats found for RouteId: {RouteId}.", routeId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting seats for RouteId: {RouteId}", routeId);
                return StatusCode(500, ex.Message);
            }
        }
    }
}