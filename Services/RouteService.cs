using AutoMapper;
using FastxWebApi.Exceptions;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FastxWebApi.Services
{
    public class RouteService : IRouteService
    {
        private readonly IRouteRepository _routeRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<RouteService> _logger;
        private readonly IBusRepository _busRepository;

        public RouteService(IRouteRepository routeRepository, IMapper mapper, ILogger<RouteService> logger, IBusRepository busRepository)
        {
            _routeRepository = routeRepository;
            _mapper = mapper;
            _logger = logger;
            _busRepository = busRepository;
        }

        public async Task<string> AddNewRoute(BusRoute busRoute)
        {
            _logger.LogInformation("Attempting to add a new route from {Origin} to {Destination} on {DepartureTime}", busRoute.Origin, busRoute.Destination, busRoute.DepartureTime);
            var bus = await _busRepository.GetById(busRoute.BusId);
            if (bus == null)
            {
                _logger.LogWarning("Failed to add new route: Bus with ID {BusId} not found.", busRoute.BusId);
                throw new NoSuchEntityException();
            }
            var result = await _routeRepository.Add(busRoute);
            if (result == null)
            {
                _logger.LogError("Failed to add new route to the database.");
                throw new Exception("Route could not be added");
            }
            _logger.LogInformation("New route added successfully with ID {RouteId}", result.RouteId);
            return "Route Added";
        }

        public async Task<string> UpdateRoute(int routeId, RouteDTO busRouteDTO)
        {
            _logger.LogInformation("Attempting to update route with ID {RouteId}", routeId);
            var route = _mapper.Map<BusRoute>(busRouteDTO);
            var result = await _routeRepository.Update(routeId, route);
            if (result == null)
            {
                _logger.LogWarning("Route with ID {RouteId} not found for update.", routeId);
                throw new NoSuchEntityException();
            }
            _logger.LogInformation("Route with ID {RouteId} updated successfully", routeId);
            return "Updated";
        }

        public async Task<RouteDTO> DeleteRoute(int routeId)
        {
            _logger.LogInformation("Attempting to delete route with ID {RouteId}", routeId);
            var route = await _routeRepository.Delete(routeId);
            if (route == null)
            {
                _logger.LogWarning("Route with ID {RouteId} not found for deletion.", routeId);
                throw new NoSuchEntityException();
            }
            _logger.LogInformation("Route with ID {RouteId} deleted successfully", routeId);
            return _mapper.Map<RouteDTO>(route);
        }

        // Corrected method signature and implementation for pagination
        public async Task<PaginatedResponeDto<RouteDTO>> GetAllRoutes(PaginationRequestDto paginationRequest)
        {
            try
            {
                _logger.LogInformation("Fetching all routes with pagination. Page: {PageNumber}, Size: {PageSize}", paginationRequest.PageNumber, paginationRequest.PageSize);
                var (routes, totalCount) = await _routeRepository.GetAllRoutesWithCount(paginationRequest);
                if (routes == null || !routes.Any())
                {
                    _logger.LogWarning("No routes found in the collection on page {PageNumber}.", paginationRequest.PageNumber);
                    throw new NoEntriessInCollectionException();
                }
                var routeDtos = _mapper.Map<IEnumerable<RouteDTO>>(routes);
                var paginatedResponse = new PaginatedResponeDto<RouteDTO>
                {
                    Items = routeDtos,
                    TotalCount = totalCount,
                    PageNumber = paginationRequest.PageNumber,
                    PageSize = paginationRequest.PageSize
                };
                _logger.LogInformation("Successfully retrieved all routes for page {PageNumber}.", paginationRequest.PageNumber);
                return paginatedResponse;
            }
            catch (NoEntriessInCollectionException)
            {
                throw;
            }
            //catch (Exception ex)
            //{
            //    //_logger.LogError(ex, "An error occurred while getting all routes.");
            //    throw new Exception("Error getting all routes", ex);
            //}
        }

        public async Task<RouteDTO> GetRouteById(int routeId)
        {
            _logger.LogInformation("Fetching route with ID: {RouteId}", routeId);
            var route = await _routeRepository.GetById(routeId);
            if (route == null)
            {
                _logger.LogWarning("Route with ID {RouteId} not found.", routeId);
                throw new NoSuchEntityException();
            }
            return _mapper.Map<RouteDTO>(route);
        }

        public async Task<IEnumerable<RouteDTO>> SearchRoutes(string origin, string destination, DateTime travelDate)
        {
            _logger.LogInformation("Searching for routes from {Origin} to {Destination} on {TravelDate}", origin, destination, travelDate.ToShortDateString());
            var routes = await _routeRepository.SearchRoutes(origin, destination, travelDate);
            if (!routes.Any())
            {
                _logger.LogWarning("No routes found for search criteria: from {Origin} to {Destination} on {TravelDate}", origin, destination, travelDate.ToShortDateString());
                throw new NoEntriessInCollectionException();
            }
            return _mapper.Map<IEnumerable<RouteDTO>>(routes);
        }

        public async Task<IEnumerable<RouteDTO>> GetRoutesByBusId(int busId)
        {
            _logger.LogInformation("Fetching routes for BusId: {BusId}", busId);
            var routes = await _routeRepository.GetRoutesByBusId(busId);
            if (!routes.Any())
            {
                _logger.LogWarning("No routes found for BusId: {BusId}", busId);
                throw new NoEntriessInCollectionException();
            }
            return _mapper.Map<IEnumerable<RouteDTO>>(routes);
        }
    }
}