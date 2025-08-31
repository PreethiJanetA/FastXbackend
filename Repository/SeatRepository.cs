using FastxWebApi.Context;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FastxWebApi.Repository
{
    // Make sure to inherit from your base RepositoryDB class and implement both interfaces
    public class SeatRepository : RepositoryDB<int, Seat>, ISeatRepository
    {
        private readonly ApplicationDbContext _context;

        public SeatRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // The remaining methods from your previous code go here, e.g.:

        // This is the implementation for the IRepository<int, Seat> base class
        public override async Task<Seat> GetById(int key)
        {
            return await _context.Seats.SingleOrDefaultAsync(s => s.SeatId == key);
        }

        public override async Task<IEnumerable<Seat>> GetAll()
        {
            return await _context.Seats.ToListAsync();
        }

        // This is the implementation for ISeatRepository
        public async Task<IEnumerable<Seat>> GetSeatsByRoute(int routeId)
        {
            return await _context.Seats.Where(s => s.RouteId == routeId).ToListAsync();
        }

        // This is the implementation for ISeatRepository
        public async Task<(IEnumerable<Seat> seats, int totalCount)> GetPaginatedSeatsByRoute(int routeId, PaginationRequestDto paginationRequest)
        {
            var query = _context.Seats.Where(s => s.RouteId == routeId).AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}