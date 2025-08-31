using System;
using FastxWebApi.Context;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FastxWebApi.Repository
{
    public class BookingRepository : RepositoryDB<int, Booking>, IBookingRepository
    {


        public BookingRepository(ApplicationDbContext context) : base(context) { }

        public override async Task<Booking> GetById(int key)
        {
            return await _context.Bookings.SingleOrDefaultAsync(b => b.BookingId == key);
        }

       


        public async Task<IEnumerable<object>> GetSeatsByBookingId(int bookingId, int userId)
        {
            var seats = await _context.BookingsSeats.Include(bs => bs.Seat).Where(bs => bs.BookingId == bookingId && bs.Booking.UserId == userId)
                .Select(bs => new SeatDTO { SeatId = bs.Seat.SeatId, SeatNumber = bs.Seat.SeatNumber }).ToListAsync();

            return seats;
        }
        public async Task<(IEnumerable<Booking> bookings, int totalCount)> GetAllBookingsWithCount(PaginationRequestDto paginationRequest)
        {
            // First, get the total count of all bookings.
            int totalCount = await _context.Bookings.CountAsync();

            // Calculate the number of records to skip.
            int skipCount = (paginationRequest.PageNumber - 1) * paginationRequest.PageSize;

            // Get the paginated list of bookings.
            var bookings = await _context.Bookings
                                         .Skip(skipCount)
                                         .Take(paginationRequest.PageSize)
                                         .ToListAsync();

            // Return the paginated bookings and the total count as a tuple.
            return (bookings, totalCount);
        }
        public async Task<(IEnumerable<Booking> bookings, int totalCount)> GetBookingsByBusIdWithCount(int BusId, PaginationRequestDto paginationRequest)
        {
            // First, filter the query by BusId.
            var query = _context.Bookings.Where(b => b.Route.BusId == BusId);

            // Get the total count of filtered bookings.
            int totalCount = await query.CountAsync();

            // Calculate the number of records to skip.
            int skipCount = (paginationRequest.PageNumber - 1) * paginationRequest.PageSize;

            // Get the paginated list of bookings for the specified bus.
            var bookings = await query
                                      .Skip(skipCount)
                                      .Take(paginationRequest.PageSize)
                                      .ToListAsync();

            // Return the paginated bookings and the total count as a tuple.
            return (bookings, totalCount);
        }
        public async Task<(IEnumerable<Booking> bookings, int totalCount)> GetBookingsByUserIdWithCount(int UserId, PaginationRequestDto paginationRequest)
        {
            // First, filter the query by UserId.
            var query = _context.Bookings.Where(b => b.UserId == UserId);

            // Get the total count of filtered bookings.
            int totalCount = await query.CountAsync();

            // Calculate the number of records to skip.
            int skipCount = (paginationRequest.PageNumber - 1) * paginationRequest.PageSize;

            // Get the paginated list of bookings for the specified user.
            var bookings = await query
                                      .Skip(skipCount)
                                      .Take(paginationRequest.PageSize)
                                      .ToListAsync();

            // Return the paginated bookings and the total count as a tuple.
            return (bookings, totalCount);
        }

    }
}
