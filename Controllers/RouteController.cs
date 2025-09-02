using FastxWebApi.Exceptions;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FastxWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RouteController : ControllerBase
    {
        private readonly IRouteService _routeService;
        private readonly ILogger<RouteController> _logger;

        public RouteController(IRouteService routeService, ILogger<RouteController> logger)
        {
            _routeService = routeService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<IActionResult> AddNewRoute([FromBody] BusRoute busRoute)
        {
            try
            {
                var result = await _routeService.AddNewRoute(busRoute);
                return Ok(result);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Failed to add new route. Dependent bus not found.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while adding a new route.");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{routeId}")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<IActionResult> UpdateRoute([FromRoute] int routeId, [FromBody] RouteDTO busRouteDTO)
        {
            try
            {
                var result = await _routeService.UpdateRoute(routeId, busRouteDTO);
                return Ok(result);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Failed to update route. Route with ID {RouteId} not found.", routeId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating route with ID {RouteId}.", routeId);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{routeId}")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<IActionResult> DeleteRoute([FromRoute] int routeId)
        {
            try
            {
                var result = await _routeService.DeleteRoute(routeId);
                return Ok(result);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Failed to delete route. Route with ID {RouteId} not found.", routeId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting route with ID {RouteId}.", routeId);
                return StatusCode(500, ex.Message);
            }
        }

        // Corrected method signature to use pagination
        [HttpGet]
        [Authorize(Roles = "Admin,Bus Operator ,User")]
        public async Task<ActionResult<PaginatedResponeDto<RouteDTO>>> GetAllRoutes([FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var routes = await _routeService.GetAllRoutes(paginationRequest);
                return Ok(routes);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No routes found in the database.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all routes.");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{routeId}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<RouteDTO>> GetRouteById([FromRoute] int routeId)
        {
            try
            {
                var route = await _routeService.GetRouteById(routeId);
                return Ok(route);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "Route with ID {RouteId} not found.", routeId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting route with ID {RouteId}.", routeId);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("Search")]
        //[AllowAnonymous]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<IEnumerable<RouteDTO>>> SearchRoutes([FromQuery] string origin, [FromQuery] string destination, [FromQuery] DateTime travelDate)
        {
            try
            {
                var routes = await _routeService.SearchRoutes(origin, destination, travelDate);
                return Ok(routes);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No routes found for search criteria from {Origin} to {Destination} on {TravelDate}.", origin, destination, travelDate.ToShortDateString());
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while searching for routes.");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("Bus/{busId}")]
        [Authorize(Roles = "Admin,Bus Operator")]
        public async Task<ActionResult<IEnumerable<RouteDTO>>> GetRoutesByBusId([FromRoute] int busId)
        {
            try
            {
                var routes = await _routeService.GetRoutesByBusId(busId);
                return Ok(routes);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No routes found for BusId: {BusId}.", busId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting routes for BusId: {BusId}.", busId);
                return StatusCode(500, ex.Message);
            }
        }
    }
}