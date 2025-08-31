using FastxWebApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;



namespace FastxWebApi.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {


        }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Bus> Buses { get; set; }

        public virtual DbSet<Booking> Bookings { get; set; }

        public virtual DbSet<Refund> Refunds { get; set; }

        public virtual DbSet<Seat> Seats { get; set; }

        public virtual DbSet<BookingSeat> BookingsSeats { get; set; }

        public virtual DbSet<Payment> Payments { get; set; }

        public virtual DbSet<BusRoute> Routes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey(u => u.UserId);

            modelBuilder.Entity<User>().HasOne(u => u.Role)
                .WithMany(r => r.User)

                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<User>().HasOne(u => u.Bus)
               .WithOne(b => b.BusOperator)

               .HasForeignKey<User>(u => u.BusId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bus>().HasKey(b => b.BusId);

            modelBuilder.Entity<Bus>().HasMany(b => b.Routes)
                .WithOne(r => r.Bus)
                 .HasForeignKey(r => r.BusId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Bus>()
            .HasOne(b => b.BusOperator)
            .WithOne(u => u.Bus)
             .HasForeignKey<Bus>(b => b.BusOperatorId)
             .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BusRoute>().HasKey(r => r.RouteId);

            modelBuilder.Entity<Seat>().HasKey(s => s.SeatId);


            modelBuilder.Entity<Seat>().HasOne(s => s.Route)
                .WithMany(r => r.Seats)
                .HasForeignKey(s => s.RouteId)
                  .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>().HasKey(b => b.BookingId);

            modelBuilder.Entity<Booking>().HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)

                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>().HasKey(p => p.PaymentId);

            modelBuilder.Entity<Payment>().HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                  .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Refund>().HasKey(r => r.RefundId);

            modelBuilder.Entity<Refund>().HasOne(r => r.Booking)
                .WithOne(b => b.Refund)
                .HasForeignKey<Refund>(r => r.BookingId)

                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Refund>().HasOne(r => r.ProcessedByUser)
                .WithMany(u => u.ProcessedRefunds)

                .HasForeignKey(r => r.ProcessedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookingSeat>().HasKey(bs => bs.Id);


            modelBuilder.Entity<BookingSeat>().HasOne(bs => bs.Booking)
                .WithMany(b => b.BookingSeats)

                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<BookingSeat>().HasOne(bs => bs.Seat)
                .WithMany(s => s.BookingSeats)
                .HasForeignKey(bs => bs.SeatId)

                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
            .Property(b => b.TotalFare)
            .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Refund>()
                .Property(r => r.RefundAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BusRoute>()
                .Property(r => r.Fare)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "User" },
                new Role { RoleId = 2, RoleName = "Admin" },
                new Role { RoleId = 3, RoleName = "Bus Operator" }
            );

            modelBuilder.Entity<Bus>().HasData(
               new Bus { BusId = 1, BusName = "Volvo ", BusNumber = "KA-01-AB-8754", BusType = "AC Sleeper", TotalSeats = 40, Amenities = "Wi-Fi, Water Bottle,TV" },

               new Bus { BusId = 2, BusName = "BENZ  ", BusNumber = "TN-02-CD-9999", BusType = "Non-AC", TotalSeats = 45, Amenities = "Wi-Fi" }
           );

            modelBuilder.Entity<BusRoute>().HasData(
               new BusRoute
               {
                   RouteId = 1,
                   BusId = 1,
                   Origin = "Bangalore",
                   Destination = "Coimbatore",
                   DepartureTime = new DateTime(2025, 8, 2, 22, 0, 0),
                   ArrivalTime = new DateTime(2025, 8, 3, 6, 0, 0),
                   Fare = 1500.00m
               },
               new BusRoute
               {
                   RouteId = 2,
                   BusId = 2,
                   Origin = "Chennai",
                   Destination = "Hyderabad",
                   DepartureTime = new DateTime(2025, 8, 2, 23, 30, 0),
                   ArrivalTime = new DateTime(2025, 8, 3, 7, 30, 0),
                   Fare = 800.00m
               }
           );

            modelBuilder.Entity<Seat>().HasData(
                 new Seat { SeatId = 1, RouteId = 1, SeatNumber = "A1" }, new Seat { SeatId = 2, RouteId = 1, SeatNumber = "A2" }, new Seat { SeatId = 3, RouteId = 1, SeatNumber = "B1" },

               new Seat { SeatId = 4, RouteId = 2, SeatNumber = "C1" }, new Seat { SeatId = 5, RouteId = 2, SeatNumber = "C2" }
             );

        }

    }
}
