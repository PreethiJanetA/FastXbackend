using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FastxWebApi.Interfaces
{
    public interface IRouteRepository : IRepository<int, BusRoute>
    {
        Task<IEnumerable<BusRoute>> SearchRoutes(string origin, string destination, DateTime travelDate);
        Task<IEnumerable<BusRoute>> GetRoutesByBusId(int busId);

        Task<(IEnumerable<BusRoute>, int)> GetAllRoutesWithCount(PaginationRequestDto paginationRequest);
    }
}

