using FastxWebApi.Context;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FastxWebApi.Repository
{
    public class UserRepository : RepositoryDB<int, User>, IUserRepository
    {
        //private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<(IEnumerable<User> users, int totalCount)> GetPaginatedUsers(PaginationRequestDto paginationRequest)
        {
            var query = _context.Users.AsQueryable();

            // First, get the total count of all users without pagination.
            var totalCount = await query.CountAsync();

            // Then, apply pagination to the query and get the items.
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        public override async Task<User> GetById(int key)
        {
            return await _context.Users.Include(u => u.Role).SingleOrDefaultAsync(u => u.UserId == key);
        }

        public async Task<User> GetUserByUsername(string username)
        {
            return await _context.Users.Include(u => u.Role).SingleOrDefaultAsync(u => u.Name == username);
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.Include(u => u.Role).SingleOrDefaultAsync(u => u.Email == email);
        }

        public async override Task<IEnumerable<User>> GetAll()
        {
            return _context.Users;
        }




    }
}
