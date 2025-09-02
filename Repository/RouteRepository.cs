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
    public class RouteRepository : RepositoryDB<int, BusRoute>, IRouteRepository
    {
        private readonly ApplicationDbContext _context;

        public RouteRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // This is the correct implementation for your base repository pattern
        public override async Task<BusRoute> GetById(int key)
        {
            return await _context.Routes.SingleOrDefaultAsync(r => r.RouteId == key);
        }

        public override async Task<IEnumerable<BusRoute>> GetAll()
        {
            return await _context.Routes.ToListAsync();
        }

        public override async Task<BusRoute> Add(BusRoute entity)
        {
            _context.Routes.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public override async Task<BusRoute> Update(int key, BusRoute entity)
        {
            var existingRoute = await _context.Routes.FindAsync(key);
            if (existingRoute == null)
            {
                return null;
            }
            _context.Entry(existingRoute).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return existingRoute;
        }

        public override async Task<BusRoute> Delete(int key)
        {
            var route = await _context.Routes.FindAsync(key);
            if (route != null)
            {
                _context.Routes.Remove(route);
                await _context.SaveChangesAsync();
            }
            return route;
        }

        // New pagination method implementation
        public async Task<(IEnumerable<BusRoute>, int)> GetAllRoutesWithCount(PaginationRequestDto paginationRequest)
        {
            var query = _context.Routes.AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();
            return (items, totalCount);
        }

        public async Task<IEnumerable<BusRoute>> SearchRoutes(string origin, string destination, DateTime travelDate)
        {
            return await _context.Routes
                .Include(r => r.Bus)
                .Where(r => r.Origin == origin && r.Destination == destination && r.DepartureTime.Date == travelDate.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<BusRoute>> GetRoutesByBusId(int busId)
        {
            return await _context.Routes
                .Where(r => r.BusId == busId)
                .ToArrayAsync();
        }
    }
}