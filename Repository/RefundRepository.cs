using FastxWebApi.Context;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using FastxWebApi.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FastxWebApi.Repository
{
    public class RefundRepository : RepositoryDB<int, Refund>, IRefundRepository
    {
        private readonly ApplicationDbContext _context;

        public RefundRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Explicit implementation of the abstract method GetById
        public override async Task<Refund> GetById(int key)
        {
            return await _context.Refunds.SingleOrDefaultAsync(r => r.RefundId == key);
        }

        public async Task<IEnumerable<Refund>> GetPendingRefunds()
        {
            return await _context.Refunds.Where(r => r.Status == "Pending").ToListAsync();
        }

        public async Task<Refund> GetRefundByBookingId(int bookingId)
        {
            return await _context.Refunds.FirstOrDefaultAsync(r => r.BookingId == bookingId);
        }

        public async Task<IEnumerable<Refund>> GetRefundsByUserId(int userId)
        {
            return await _context.Refunds
                .Include(r => r.Booking)
                .Where(r => r.Booking.UserId == userId)
                .ToListAsync();
        }

        // Pagination methods implementation
        public async Task<(IEnumerable<Refund>, int)> GetAllRefundsWithCount(PaginationRequestDto paginationRequest)
        {
            var query = _context.Refunds.AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();
            return (items, totalCount);
        }

        public async Task<(IEnumerable<Refund>, int)> GetPendingRefundsWithCount(PaginationRequestDto paginationRequest)
        {
            var query = _context.Refunds.Where(r => r.Status == "Pending").AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();
            return (items, totalCount);
        }

        public async Task<(IEnumerable<Refund>, int)> GetRefundsByUserIdWithCount(int userId, PaginationRequestDto paginationRequest)
        {
            var query = _context.Refunds
                .Include(r => r.Booking)
                .Where(r => r.Booking.UserId == userId)
                .AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();
            return (items, totalCount);
        }
    }
}