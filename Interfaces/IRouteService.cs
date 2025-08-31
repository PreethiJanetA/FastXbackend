using FastxWebApi.Models.DTOs;
using FastxWebApi.Models;

namespace FastxWebApi.Interfaces
{
    public interface IRouteService
    {
        Task<string> AddNewRoute(BusRoute busRoute);
        Task<string> UpdateRoute(int routeId, RouteDTO busRouteDTO);
        Task<RouteDTO> DeleteRoute(int routeId);

        // Update the return type and parameters for pagination
        Task<PaginatedResponeDto<RouteDTO>> GetAllRoutes(PaginationRequestDto paginationRequest);

        Task<RouteDTO> GetRouteById(int routeId);
        Task<IEnumerable<RouteDTO>> SearchRoutes(string origin, string destination, DateTime travelDate);
        Task<IEnumerable<RouteDTO>> GetRoutesByBusId(int busId);
    }
}