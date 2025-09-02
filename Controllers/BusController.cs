using FastxWebApi.Exceptions;
using FastxWebApi.Filter;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FastxWebApi.Controllers
{
    [Route("api/[controller]")]
    [CustomExceptionFilter]
    [EnableCors("DefaultCORS")]
    [ApiController]
    public class BusesController : ControllerBase
    {
        private readonly IBusService _busService;
        private readonly ILogger<BusesController> _logger;

        public BusesController(IBusService busService, ILogger<BusesController> logger)
        {
            _busService = busService;
            _logger = logger;
        }

        [HttpPost("addBus")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<IActionResult> AddBus(BusDTO busDTO)
        {
            try
            {
                var result = await _busService.AddBus(busDTO);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while adding a bus.");
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("deleteBus/{id}")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<IActionResult> DeleteBus(int id)
        {
            try
            {
                var result = await _busService.DeleteBus(id);
                return Ok(result);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Deletion failed: BusId {BusId} not found.", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting BusId {BusId}.", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("updateBus/{id}")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<IActionResult> UpdateBus(int id, BusDTO busDTO)
        {
            try
            {
                var result = await _busService.UpdateBus(id, busDTO);
                return Ok(result);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Update failed: BusId {BusId} not found.", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating BusId {BusId}.", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAllBuses")]
        [Authorize(Roles = "Admin,Bus Operator,User")]
        [HttpOptions]
        [AllowAnonymous] 
        public async Task<ActionResult<PaginatedResponeDto<BusDTO>>> GetAllBuses([FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var buses = await _busService.GetAllBuses(paginationRequest);
                return Ok(buses);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No buses found in the collection.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while fetching all buses.");
                return StatusCode(500, "An error occurred while getting all buses.");
            }
        }

        [HttpGet("GetBusById/{id}")]
        [Authorize(Roles = "Admin,Bus Operator,User")]
        public async Task<ActionResult<BusDTO>> GetBusById(int id)
        {
            try
            {
                var bus = await _busService.GetBusById(id);
                return Ok(bus);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Bus with ID {id} not found.", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting BusId {id}.", id);
                return StatusCode(500, "An error occurred while getting the bus.");
            }
        }
    }
}
