using AutoMapper;
using FastxWebApi.Context;
using FastxWebApi.Exceptions;
using FastxWebApi.Interfaces;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using FastxWebApi.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FastxWebApi.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRepository<int, BookingSeat> _bookingSeatRepository;
        private readonly IRouteRepository _routeRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;
        private readonly IRefundRepository _refundRepository;
        private readonly ILogger<BookingService> _logger;


        public BookingService(IBookingRepository bookingRepository, IRepository<int, BookingSeat> bookingSeatRepository, IRefundRepository refundRepository, IRouteRepository routeRepository, ISeatRepository seatRepository, IMapper mapper, ApplicationDbContext context, ILogger<BookingService> logger)
        {
            _bookingRepository = bookingRepository;
            _routeRepository = routeRepository;
            _seatRepository = seatRepository;
            _bookingSeatRepository = bookingSeatRepository;
            _mapper = mapper;
            _context = context;
            _logger = logger;
            _refundRepository = refundRepository;

        }

        public async Task<string> BookTicket(BookingRequestDTO bookingRequestDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _logger.LogInformation("Attempting to book ticket for RouteId: {RouteId} by UserId: {UserId}", bookingRequestDTO.RouteId, bookingRequestDTO.UserId);

                var route = await _routeRepository.GetById(bookingRequestDTO.RouteId);
                if (route == null)
                {
                    _logger.LogWarning("Booking failed: RouteId {RouteId} not found.", bookingRequestDTO.RouteId);
                    throw new NoSuchEntityException();
                }

                var allSeatsOnRoute = await _seatRepository.GetSeatsByRoute(bookingRequestDTO.RouteId);

                // Check for duplicate booking by same user
                bool hasDuplicateSeats = await _context.BookingsSeats
                      .Include(bs => bs.Seat)
                      .Include(bs => bs.Booking)
                      .AnyAsync(bs =>
                                 bs.Booking.UserId == bookingRequestDTO.UserId &&
                                 bs.Booking.RouteId == bookingRequestDTO.RouteId &&
                                 bookingRequestDTO.SeatNumbers.Contains(bs.Seat.SeatNumber));

                if (hasDuplicateSeats)
                {
                    _logger.LogWarning("Booking failed: User {UserId} tried to book the same seat(s) again for RouteId: {RouteId}", bookingRequestDTO.UserId, bookingRequestDTO.RouteId);
                    throw new DuplicateBookingException("You have already booked one or more of these seats for this route.");
                }

                var seatsToBook = allSeatsOnRoute.Where(s => bookingRequestDTO.SeatNumbers.Contains(s.SeatNumber)).ToList();

                if (seatsToBook.Count != bookingRequestDTO.SeatNumbers.Count)
                {
                    _logger.LogWarning("Booking failed: One or more requested seats are not available or do not exist for RouteId: {RouteId}", bookingRequestDTO.RouteId);
                    throw new Exception("One or more requested seats are not available or do not exist.");
                }

                var booking = _mapper.Map<Booking>(bookingRequestDTO);
                booking.NoOfSeats = seatsToBook.Count;
                booking.TotalFare = route.Fare * booking.NoOfSeats;

                var addedBooking = await _bookingRepository.Add(booking);
                if (addedBooking == null)
                {
                    _logger.LogError("Failed to book ticket. Database operation failed.");
                    throw new Exception("Failed to book ticket.");
                }

                foreach (var seat in seatsToBook)
                {
                    var bookingSeat = new BookingSeat
                    {
                        BookingId = addedBooking.BookingId,
                        SeatId = seat.SeatId
                    };
                    await _bookingSeatRepository.Add(bookingSeat);
                }

                await transaction.CommitAsync();

                _logger.LogInformation("Ticket booked successfully. Booking ID: {BookingId}", addedBooking.BookingId);
                return $"Ticket booked successfully. Booking ID: {addedBooking.BookingId}";
            }
            catch (NoSuchEntityException)
            {
                await transaction.RollbackAsync();
                throw;
            }
            catch (DuplicateBookingException ex)
            {
                await transaction.RollbackAsync();
                _logger.LogWarning(ex.Message);
                throw;  // Rethrow to preserve the specific error message
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "An error occurred while booking ticket for RouteId: {RouteId} by UserId: {UserId}", bookingRequestDTO.RouteId, bookingRequestDTO.UserId);
                throw;
            }
        }

        public async Task<BookingResponseDTO> GetBookingById(int id)
        {
            _logger.LogInformation("Fetching booking by ID: {id}", id);
            var booking = await _bookingRepository.GetById(id);

            if (booking == null)
            {
                _logger.LogWarning("Booking with ID {id} not found.", id);
                throw new NoSuchEntityException($"Booking with ID {id} not found.");
            }

            return _mapper.Map<BookingResponseDTO>(booking);
        }
        public async Task<string> CancelBooking(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _logger.LogInformation("Attempting to cancel booking with ID: {BookingId}", id);

                var booking = await _bookingRepository.GetById(id);
                if (booking == null)
                {
                    _logger.LogWarning("Cancellation failed: BookingId {BookingId} not found.", id);

                    throw new NoSuchEntityException();
                }

                // Add a check to prevent canceling an already canceled booking
                if (booking.Status == "Canceled" || booking.Status == "Refunded")
                {
                    _logger.LogWarning("Cancellation failed: BookingId {BookingId} is already in status {Status}.", id, booking.Status);

                    return $"Booking with ID {id} has already been canceled or refunded.";
                }

                // Step 1: Update the booking status
                booking.Status = "Canceled";
                await _bookingRepository.Update(booking.BookingId, booking);

                // Step 2: Create a new refund record
                var newRefund = new Refund
                {
                    BookingId = booking.BookingId,
                    RefundAmount = booking.TotalFare, // Implement a custom refund calculation here if needed
                    Status = "Pending",
                    RefundDate = DateTime.Now
                };
                await _refundRepository.Add(newRefund);

                // Commit the transaction if all steps succeed
                await transaction.CommitAsync();
                _logger.LogInformation("Booking {BookingId} successfully canceled. Refund request created with ID: {RefundId}", id, newRefund.RefundId);

                return $"Booking with ID {id} successfully canceled. A refund request has been created with ID: {newRefund.RefundId}.";
            }
            catch (NoSuchEntityException)
            {
                // If an error occurs, roll back the transaction
                await transaction.RollbackAsync();
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "An error occurred while canceling booking with ID: {BookingId}", id);

                // Log the exception and throw a new, user-friendly exception
                throw;
            }
        }


        public async Task<string> CancelSelectedSeats(CancelSeatsDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

                _logger.LogInformation("Attempting to cancel seats for BookingId: {BookingId}", dto.BookingId);

                var booking = await _bookingRepository.GetById(dto.BookingId);
                if (booking == null)
                {
                    _logger.LogWarning("Seat cancellation failed: BookingId {BookingId} not found.", dto.BookingId);

                    throw new NoSuchEntityException();
                }
                var allBookingSeats = await _bookingSeatRepository.GetAll();
                var seatsToCancel = allBookingSeats.Where(bs => bs.BookingId == dto.BookingId && dto.SeatIds.Contains(bs.SeatId)).ToList();

                if (!seatsToCancel.Any())
                {
                    _logger.LogWarning("Seat cancellation failed: No matching seats found for cancellation in BookingId {BookingId}.", dto.BookingId);
                    throw new Exception("No matching seats found for cancellation.");
                }

                foreach (var bookingSeat in seatsToCancel)
                {
                    await _bookingSeatRepository.Delete(bookingSeat.Id);
                }


                booking.NoOfSeats -= seatsToCancel.Count;
                booking.TotalFare = booking.TotalFare / (booking.NoOfSeats + seatsToCancel.Count) * booking.NoOfSeats;

                await _bookingRepository.Update(booking.BookingId, booking);
                await transaction.CommitAsync();
                _logger.LogInformation("Seats for BookingId {BookingId} cancelled successfully.", dto.BookingId);

                return $"Seats for BookingId {dto.BookingId} cancelled successfully.";
            }
            catch (NoSuchEntityException)
            {
                await transaction.RollbackAsync();
                throw;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                _logger.LogError("An error occurred while cancelling seats for BookingId: {BookingId}", dto.BookingId);

                throw new Exception("Error cancelling seats.");
            }
        }

        public async Task<PaginatedResponeDto<BookingResponseDTO>> GetAllBookings(PaginationRequestDto paginationRequest)
        {
            try
            {
                _logger.LogInformation("Fetching all bookings with pagination. Page: {PageNumber}, Size: {PageSize}", paginationRequest.PageNumber, paginationRequest.PageSize);

                // Call the new repository method that returns both the items and the total count
                var (bookings, totalCount) = await _bookingRepository.GetAllBookingsWithCount(paginationRequest);

                if (bookings == null || !bookings.Any())
                {
                    _logger.LogWarning("No bookings found in the collection on page {PageNumber}.", paginationRequest.PageNumber);
                    throw new NoEntriessInCollectionException();
                }

                // Map the paginated list of domain models to DTOs
                var bookingDtos = _mapper.Map<IEnumerable<BookingResponseDTO>>(bookings);

                // Create the paginated response DTO
                var paginatedResponse = new PaginatedResponeDto<BookingResponseDTO>
                {
                    Items = bookingDtos,
                    TotalCount = totalCount,
                    PageNumber = paginationRequest.PageNumber,
                    PageSize = paginationRequest.PageSize
                };

                _logger.LogInformation("Successfully retrieved bookings for page {PageNumber}.", paginationRequest.PageNumber);
                return paginatedResponse;
            }
            catch (NoEntriessInCollectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting All Bookings with pagination.");
                throw new Exception("Error getting All Bookings.", ex);
            }
        }

        public async Task<PaginatedResponeDto<BookingResponseDTO>> GetBookingsByUser(int UserId, PaginationRequestDto paginationRequest)
        {
            try
            {
                _logger.LogInformation("Fetching bookings for UserId: {UserId} with pagination. Page: {PageNumber}, Size: {PageSize}", UserId, paginationRequest.PageNumber, paginationRequest.PageSize);

                // Call the repository method for a specific user
                var (bookings, totalCount) = await _bookingRepository.GetBookingsByUserIdWithCount(UserId, paginationRequest);

                if (bookings == null || !bookings.Any())
                {
                    _logger.LogWarning("No bookings found for UserId: {UserId} on page {PageNumber}.", UserId, paginationRequest.PageNumber);
                    throw new NoEntriessInCollectionException();
                }

                var bookingDtos = _mapper.Map<IEnumerable<BookingResponseDTO>>(bookings);

                var paginatedResponse = new PaginatedResponeDto<BookingResponseDTO>
                {
                    Items = bookingDtos,
                    TotalCount = totalCount,
                    PageNumber = paginationRequest.PageNumber,
                    PageSize = paginationRequest.PageSize
                };

                _logger.LogInformation("Successfully retrieved bookings for UserId: {UserId} on page {PageNumber}", UserId, paginationRequest.PageNumber);
                return paginatedResponse;
            }
            catch (NoEntriessInCollectionException)
            {
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An error occurred while getting bookings for UserId: {UserId} with pagination.", UserId);
                throw new Exception("Error getting Bookings by user Id.", e);
            }
        }

        public async Task<PaginatedResponeDto<BookingResponseDTO>> GetBookingsByBusId(int BusId, PaginationRequestDto paginationRequest)
        {
            try
            {
                _logger.LogInformation("Fetching bookings for BusId: {BusId} with pagination. Page: {PageNumber}, Size: {PageSize}", BusId, paginationRequest.PageNumber, paginationRequest.PageSize);

                // Call the repository method for a specific bus
                var (bookings, totalCount) = await _bookingRepository.GetBookingsByBusIdWithCount(BusId, paginationRequest);

                if (bookings == null || !bookings.Any())
                {
                    _logger.LogWarning("No bookings found for BusId: {BusId} on page {PageNumber}.", BusId, paginationRequest.PageNumber);
                    throw new NoEntriessInCollectionException();
                }

                var bookingDtos = _mapper.Map<IEnumerable<BookingResponseDTO>>(bookings);

                var paginatedResponse = new PaginatedResponeDto<BookingResponseDTO>
                {
                    Items = bookingDtos,
                    TotalCount = totalCount,
                    PageNumber = paginationRequest.PageNumber,
                    PageSize = paginationRequest.PageSize
                };

                _logger.LogInformation("Successfully retrieved bookings for BusId: {BusId} on page {PageNumber}", BusId, paginationRequest.PageNumber);
                return paginatedResponse;
            }
            catch (NoEntriessInCollectionException)
            {
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An error occurred while getting bookings for BusId: {BusId} with pagination.", BusId);
                throw new Exception("Error getting Booking by bus id.", e);
            }
        }

        async Task<IEnumerable<object>> IBookingService.GetSeatsByBookingId(int BookingId, int UserId)
        {
            try
            {
                _logger.LogInformation("Fetching seats for BookingId: {BookingId} by UserId: {UserId}", BookingId, UserId);

                var seats = await _bookingRepository.GetSeatsByBookingId(BookingId, UserId);
                if (seats == null || !seats.Any())
                {
                    _logger.LogWarning("No seats found for BookingId: {BookingId}.", BookingId);

                    throw new NoEntriessInCollectionException();
                }
                _logger.LogInformation("Successfully retrieved seats for BookingId: {BookingId}", BookingId);

                return seats;
            }
            catch (NoEntriessInCollectionException)
            {
                throw;
            }
            catch (Exception)
            {
                _logger.LogError("An error occurred while fetching seats for BookingId: {BookingId}", BookingId);

                throw new Exception("Error while fetching seats.");
            }

        }
    }
}
