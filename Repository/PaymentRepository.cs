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
    public class PaymentRepository : RepositoryDB<int, Payment>, IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Payment> GetPaymentByBookingId(int bookingId)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.User)
                .Include(p => p.Booking)
                .ThenInclude(b => b.Route)
                .FirstOrDefaultAsync(p => p.BookingId == bookingId);
        }

        public async Task<(IEnumerable<Payment>, int)> GetAllPaymentsWithCount(PaginationRequestDto paginationRequest)
        {
            var query = _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.User)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<(IEnumerable<Payment>, int)> GetPaymentsByUserIdWithCount(int userId, PaginationRequestDto paginationRequest)
        {
            var query = _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.User)
                .Where(p => p.Booking.UserId == userId)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((paginationRequest.PageNumber - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public override Task<Payment> GetById(int key)
        {
            return _context.Payments.Include(p => p.Booking).ThenInclude(b => b.User).FirstOrDefaultAsync(p => p.PaymentId == key);
        }

        public override Task<IEnumerable<Payment>> GetAll()
        {
            return base.GetAll();
        }

        public override Task<Payment> Add(Payment entity)
        {
            return base.Add(entity);
        }

        public override Task<Payment> Update(int key, Payment entity)
        {
            return base.Update(key, entity);
        }

        public override Task<Payment> Delete(int key)
        {
            return base.Delete(key);
        }
    }
}
