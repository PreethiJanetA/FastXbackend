using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IBusRepository : IRepository<int, Bus>
    {
        Task<(IEnumerable<Bus>, int)> GetAllBusesWithCount(PaginationRequestDto paginationRequest);

    }
}
