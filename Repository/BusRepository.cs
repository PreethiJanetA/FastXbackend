using System;
using FastxWebApi.Context;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FastxWebApi.Repository
{
    public class BusRepository : RepositoryDB<int, Bus>, IBusRepository
    {
        private readonly ApplicationDbContext _context; // Add this line to access the context for the new method

        public BusRepository(ApplicationDbContext context) : base(context)
        {
            _context = context; // Initialize the context in the constructor
        }

        public override async Task<Bus> GetById(int key)
        {
            return await _context.Buses.SingleOrDefaultAsync(b => b.BusId == key);
        }

        public async Task<IEnumerable<Bus>> GetAvailableBuses()
        {
            // Sample logic (you can adjust based on your logic)
            return await _context.Buses
                .Include(b => b.Routes)
                .Where(b => b.Routes.Any(r => r.DepartureTime > DateTime.Now))
                .ToListAsync();
        }

        public async Task<IEnumerable<Bus>> GetBusesByOperatorId(int operatorId)
        {
            // There seems to be a mistake here, BusId should not be compared with operatorId.
            // Assuming there is an OperatorId foreign key on the Bus model.
            return await _context.Buses.Where(b => b.BusOperatorId == operatorId).ToListAsync();
        }

        public async Task<Bus> GetBusByNumber(string busNumber)
        {
            return await _context.Buses.FirstOrDefaultAsync(b => b.BusNumber == busNumber);
        }

        // Add this new method to support pagination in the BusService
        public async Task<(IEnumerable<Bus>, int)> GetAllBusesWithCount(PaginationRequestDto paginationRequest)
        {
            var query = _context.Buses.AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();
            return (items, totalCount);
        }
    }
}