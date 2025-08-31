using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IUserRepository : IRepository<int, User>
    {

        public Task<User> GetUserByUsername(string username);
        Task<(IEnumerable<User> users, int totalCount)> GetPaginatedUsers(PaginationRequestDto paginationRequest);

        Task<User> GetUserByEmail(string email);

    }
}
