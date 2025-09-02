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
            // 1. User and Role Relationship (One-to-Many)
        modelBuilder.Entity<User>().HasKey(u => u.UserId);
        modelBuilder.Entity<User>().HasOne(u => u.Role)
            .WithMany(r => r.User)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        // 2. User (BusOperator) and Bus Relationship (One-to-Many)
        // Corrected: A User can be a BusOperator who manages multiple Buses.
        modelBuilder.Entity<User>().HasMany(u => u.Bus)
            .WithOne(b => b.BusOperator)
            .HasForeignKey(b => b.BusOperatorId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // 3. Bus Entity Configuration
        modelBuilder.Entity<Bus>().HasKey(b => b.BusId);
        modelBuilder.Entity<Bus>().ToTable("Buses");

        // Bus and Route Relationship (One-to-Many)
        modelBuilder.Entity<Bus>().HasMany(b => b.Routes)
            .WithOne(r => r.Bus)
            .HasForeignKey(r => r.BusId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Bus and Seat Relationship (One-to-Many)
        // Corrected: A physical Bus has many Seats.
        modelBuilder.Entity<Bus>().HasMany(b => b.Seats)
            .WithOne(s => s.Bus)
            .HasForeignKey(s => s.BusId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // 4. Seat and BusRoute Relationship (One-to-Many)
        // A Seat is linked to a specific BusRoute
        modelBuilder.Entity<Seat>().HasKey(s => s.SeatId);
        modelBuilder.Entity<Seat>()
            .HasOne(s => s.Route)
            .WithMany(r => r.Seats)
            .HasForeignKey(s => s.RouteId)
            .OnDelete(DeleteBehavior.Restrict);


        // 5. Booking and User Relationship (One-to-Many)
        modelBuilder.Entity<Booking>().HasKey(b => b.BookingId);
        modelBuilder.Entity<Booking>().HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // 6. Booking and BusRoute Relationship (One-to-Many)
        modelBuilder.Entity<Booking>().HasOne(b => b.Route)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
           .Property(b => b.BookingDate)
           .HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Payment>()
          .Property(p => p.PaymentDate)
          .HasDefaultValueSql("GETDATE()");
          //  modelBuilder.Entity<Refund>()
          //.Property(r => r.RefundDate)
          //.HasDefaultValueSql("GETDATE()");

            // 7. Payment and Booking Relationship (One-to-One)
            modelBuilder.Entity<Payment>().HasKey(p => p.PaymentId);
        modelBuilder.Entity<Payment>().HasOne(p => p.Booking)
            .WithOne(b => b.Payment)
            .HasForeignKey<Payment>(p => p.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        // 8. Refund and Booking Relationship (One-to-One)
        modelBuilder.Entity<Refund>().HasKey(r => r.RefundId);
        modelBuilder.Entity<Refund>().HasOne(r => r.Booking)
            .WithOne(b => b.Refund)
            .HasForeignKey<Refund>(r => r.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        // 9. Refund and User (Processor) Relationship (One-to-Many)
        modelBuilder.Entity<Refund>().HasOne(r => r.ProcessedByUser)
            .WithMany(u => u.ProcessedRefunds)
            .HasForeignKey(r => r.ProcessedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // 10. BookingSeat and Booking Relationship (One-to-Many)
        modelBuilder.Entity<BookingSeat>().HasKey(bs => bs.Id);
        modelBuilder.Entity<BookingSeat>().ToTable("BookingsSeats");
        modelBuilder.Entity<BookingSeat>().HasOne(bs => bs.Booking)
            .WithMany(b => b.BookingSeats)
            .HasForeignKey(bs => bs.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        // 11. BookingSeat and Seat Relationship (One-to-Many)
        modelBuilder.Entity<BookingSeat>().HasOne(bs => bs.Seat)
            .WithMany(s => s.BookingSeats)
            .HasForeignKey(bs => bs.SeatId)
            .OnDelete(DeleteBehavior.Restrict);

        // Data Type Precision for financial values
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
            modelBuilder.Entity<BusRoute>().HasKey(br => br.RouteId);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "User" },
                new Role { RoleId = 2, RoleName = "Admin" },
                new Role { RoleId = 3, RoleName = "Bus Operator" }
            );

            modelBuilder.Entity<Bus>().HasData(
     new Bus { BusId = 1, BusName = "Volvo", BusNumber = "TN-01-AB-1234", BusType = "AC Sleeper", TotalSeats = 15, Amenities = "Wi-Fi, TV, Charger", BusOperatorId = 8 },
     new Bus { BusId = 2, BusName = "Benz", BusNumber = "TN-02-CD-5678", BusType = "Non-AC", TotalSeats = 20, Amenities = "Wi-Fi", BusOperatorId = 8 },
     new Bus { BusId = 3, BusName = "Scania", BusNumber = "TN-03-EF-9101", BusType = "AC", TotalSeats = 10, Amenities = "Wi-Fi, Water Bottle", BusOperatorId = 8 },
     new Bus { BusId = 4, BusName = "Ashok Leyland", BusNumber = "TN-04-GH-1213", BusType = "Non-AC", TotalSeats = 20, Amenities = "TV", BusOperatorId = 8 },
     new Bus { BusId = 5, BusName = "Tata", BusNumber = "TN-05-IJ-1415", BusType = "AC Sleeper", TotalSeats = 30, Amenities = "Wi-Fi, Water Bottle, TV, Charger", BusOperatorId = 9 },
     new Bus { BusId = 6, BusName = "Eicher", BusNumber = "TN-06-KL-1617", BusType = "Non-AC", TotalSeats = 18, Amenities = "Wi-Fi", BusOperatorId = 9 },
     new Bus { BusId = 7, BusName = "Mahindra", BusNumber = "TN-07-MN-1819", BusType = "AC", TotalSeats = 15, Amenities = "Wi-Fi, TV", BusOperatorId = 9 },
     new Bus { BusId = 8, BusName = "Volvo B7RLE", BusNumber = "KA-08-OP-2022", BusType = "AC Seater", TotalSeats = 20, Amenities = "Wi-Fi, TV, Recliner", BusOperatorId = 10 },
     new Bus { BusId = 9, BusName = "Tata Marcopolo", BusNumber = "MH-09-QR-2324", BusType = "Non-AC", TotalSeats = 30, Amenities = "Charging Port, Water Bottle", BusOperatorId = 10 },
     new Bus { BusId = 10, BusName = "Isuzu", BusNumber = "GJ-10-ST-2526", BusType = "AC Sleeper", TotalSeats = 36, Amenities = "Wi-Fi, Blanket, Charger", BusOperatorId = 10 },
     new Bus { BusId = 11, BusName = "Force Motors", BusNumber = "AP-11-UV-2728", BusType = "Non-AC", TotalSeats = 32, Amenities = "TV, Water Bottle", BusOperatorId = 8 },
     new Bus { BusId = 12, BusName = "Volvo 9400XL", BusNumber = "DL-12-WX-2930", BusType = "AC Sleeper", TotalSeats = 38, Amenities = "Wi-Fi, Charging Port, TV", BusOperatorId = 9 },
     new Bus { BusId = 13, BusName = "Leyland Eagle", BusNumber = "RJ-13-ZA-3132", BusType = "Non-AC", TotalSeats = 25, Amenities = "Water Bottle, TV", BusOperatorId = 10 },
     new Bus { BusId = 14, BusName = "Tata Ultra", BusNumber = "WB-14-BC-3334", BusType = "AC", TotalSeats = 34, Amenities = "Wi-Fi, Water Bottle, Charger", BusOperatorId = 8 },
     new Bus { BusId = 15, BusName = "Benz 1624", BusNumber = "KL-15-DE-3536", BusType = "AC Seater", TotalSeats = 41, Amenities = "Wi-Fi, Recliner, Blanket", BusOperatorId = 10 }
 );

            modelBuilder.Entity<BusRoute>().HasData(
    new BusRoute { RouteId = 1, BusId = 1, Origin = "Bangalore", Destination = "Chidambaram", DepartureTime = new DateTime(2025, 9, 27, 22, 0, 0), ArrivalTime = new DateTime(2025, 9, 28, 6, 0, 0), Fare = 1500.00m },
    new BusRoute { RouteId = 2, BusId = 2, Origin = "Chennai", Destination = "Cuddalore", DepartureTime = new DateTime(2025, 9, 15, 23, 30, 0), ArrivalTime = new DateTime(2025, 9, 16, 7, 30, 0), Fare = 800.00m },
    new BusRoute { RouteId = 3, BusId = 3, Origin = "Chennai", Destination = "CDM", DepartureTime = new DateTime(2025, 10, 5, 20, 0, 0), ArrivalTime = new DateTime(2025, 10, 6, 5, 0, 0), Fare = 600.00m },
    new BusRoute { RouteId = 4, BusId = 4, Origin = "Chennai", Destination = "Cuddalore", DepartureTime = new DateTime(2025, 10, 20, 21, 45, 0), ArrivalTime = new DateTime(2025, 10, 21, 6, 30, 0), Fare = 800.00m },
    new BusRoute { RouteId = 5, BusId = 5, Origin = "Rameshwaram", Destination = "CDM", DepartureTime = new DateTime(2025, 11, 10, 19, 0, 0), ArrivalTime = new DateTime(2025, 11, 11, 5, 30, 0), Fare = 1800.00m },
    new BusRoute { RouteId = 6, BusId = 6, Origin = "Kovai", Destination = "CDM", DepartureTime = new DateTime(2025, 11, 25, 23, 0, 0), ArrivalTime = new DateTime(2025, 11, 26, 8, 0, 0), Fare = 2800.00m },
    new BusRoute { RouteId = 7, BusId = 7, Origin = "Bangalore", Destination = "Chennai", DepartureTime = new DateTime(2025, 11, 15, 22, 0, 0), ArrivalTime = new DateTime(2025, 11, 16, 6, 0, 0), Fare = 1200.00m },
    new BusRoute { RouteId = 8, BusId = 8, Origin = "Hyderabad", Destination = "Vijayawada", DepartureTime = new DateTime(2025, 9, 12, 21, 0, 0), ArrivalTime = new DateTime(2025, 9, 13, 3, 45, 0), Fare = 600.00m },
    new BusRoute { RouteId = 9, BusId = 9, Origin = "Delhi", Destination = "Manali", DepartureTime = new DateTime(2025, 12, 24, 17, 30, 0), ArrivalTime = new DateTime(2025, 12, 25, 7, 45, 0), Fare = 2200.00m },
    new BusRoute { RouteId = 10, BusId = 10, Origin = "Mumbai", Destination = "Pune", DepartureTime = new DateTime(2025, 10, 11, 15, 0, 0), ArrivalTime = new DateTime(2025, 10, 11, 20, 0, 0), Fare = 700.00m },
    new BusRoute { RouteId = 11, BusId = 11, Origin = "Coimbatore", Destination = "Madurai", DepartureTime = new DateTime(2025, 11, 2, 7, 0, 0), ArrivalTime = new DateTime(2025, 11, 2, 12, 30, 0), Fare = 650.00m },
    new BusRoute { RouteId = 12, BusId = 12, Origin = "Goa", Destination = "Bangalore", DepartureTime = new DateTime(2025, 9, 18, 20, 0, 0), ArrivalTime = new DateTime(2025, 9, 19, 9, 0, 0), Fare = 1800.00m },
    new BusRoute { RouteId = 13, BusId = 13, Origin = "Pune", Destination = "Nashik", DepartureTime = new DateTime(2025, 10, 13, 6, 0, 0), ArrivalTime = new DateTime(2025, 10, 13, 13, 0, 0), Fare = 550.00m },
    new BusRoute { RouteId = 14, BusId = 14, Origin = "Chennai", Destination = "Madurai", DepartureTime = new DateTime(2025, 12, 5, 21, 30, 0), ArrivalTime = new DateTime(2025, 12, 6, 6, 0, 0), Fare = 900.00m },
    new BusRoute { RouteId = 15, BusId = 15, Origin = "Bangalore", Destination = "Kochi", DepartureTime = new DateTime(2025, 11, 28, 20, 45, 0), ArrivalTime = new DateTime(2025, 11, 29, 7, 30, 0), Fare = 1400.00m }
);



            modelBuilder.Entity<Seat>().HasData(
            // Bus/Route 1
            new Seat { SeatId = 1, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 2, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 3, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 4, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 5, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 6, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 7, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 8, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 9, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 10, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 11, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 12, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 13, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 14, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 15, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 16, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 17, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 18, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 19, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 20, BusId = 1, IsBooked = false, RouteId = 1, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 2
            new Seat { SeatId = 21, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 22, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 23, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 24, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 25, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 26, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 27, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 28, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 29, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 30, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 31, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 32, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 33, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 34, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 35, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 36, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 37, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 38, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 39, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 40, BusId = 2, IsBooked = false, RouteId = 2, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 3
            new Seat { SeatId = 41, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 42, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 43, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 44, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 45, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 46, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 47, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 48, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 49, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 50, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 51, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 52, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 53, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 54, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 55, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 56, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 57, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 58, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 59, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 60, BusId = 3, IsBooked = false, RouteId = 3, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 4
            new Seat { SeatId = 61, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 62, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 63, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 64, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 65, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 66, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 67, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 68, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 69, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 70, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 71, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 72, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 73, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 74, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 75, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 76, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 77, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 78, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 79, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 80, BusId = 4, IsBooked = false, RouteId = 4, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 5
            new Seat { SeatId = 81, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 82, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 83, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 84, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 85, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 86, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 87, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 88, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 89, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 90, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 91, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 92, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 93, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 94, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 95, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 96, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 97, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 98, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 99, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 100, BusId = 5, IsBooked = false, RouteId = 5, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 6
            new Seat { SeatId = 101, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 102, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 103, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 104, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 105, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 106, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 107, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 108, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 109, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 110, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 111, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 112, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 113, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 114, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 115, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 116, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 117, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 118, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 119, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 120, BusId = 6, IsBooked = false, RouteId = 6, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 7
            new Seat { SeatId = 121, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 122, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 123, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 124, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 125, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 126, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 127, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 128, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 129, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 130, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 131, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 132, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 133, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 134, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 135, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 136, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 137, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 138, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 139, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 140, BusId = 7, IsBooked = false, RouteId = 7, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 8
            new Seat { SeatId = 141, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 142, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 143, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 144, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 145, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 146, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 147, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 148, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 149, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 150, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 151, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 152, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 153, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 154, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 155, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 156, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 157, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 158, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 159, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 160, BusId = 8, IsBooked = false, RouteId = 8, SeatNumber = "D5", Status = "Active" },
            // Bus/Route 9
            new Seat { SeatId = 161, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "A1", Status = "Active" },
            new Seat { SeatId = 162, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "A2", Status = "Active" },
            new Seat { SeatId = 163, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "A3", Status = "Active" },
            new Seat { SeatId = 164, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "A4", Status = "Active" },
            new Seat { SeatId = 165, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "A5", Status = "Active" },
            new Seat { SeatId = 166, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "B1", Status = "Active" },
            new Seat { SeatId = 167, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "B2", Status = "Active" },
            new Seat { SeatId = 168, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "B3", Status = "Active" },
            new Seat { SeatId = 169, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "B4", Status = "Active" },
            new Seat { SeatId = 170, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "B5", Status = "Active" },
            new Seat { SeatId = 171, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "C1", Status = "Active" },
            new Seat { SeatId = 172, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "C2", Status = "Active" },
            new Seat { SeatId = 173, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "C3", Status = "Active" },
            new Seat { SeatId = 174, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "C4", Status = "Active" },
            new Seat { SeatId = 175, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "C5", Status = "Active" },
            new Seat { SeatId = 176, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "D1", Status = "Active" },
            new Seat { SeatId = 177, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "D2", Status = "Active" },
            new Seat { SeatId = 178, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "D3", Status = "Active" },
            new Seat { SeatId = 179, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "D4", Status = "Active" },
            new Seat { SeatId = 180, BusId = 9, IsBooked = false, RouteId = 9, SeatNumber = "D5", Status = "Active" }
        );

            modelBuilder.Entity<Booking>().HasData(
        new Booking { BookingId = 1, UserId = 3, RouteId = 1, BookingDate = new DateTime(2025, 8, 25, 10, 0, 0), NoOfSeats = 1, TotalFare = 1500.00m, Status = "Cancelled", IsDeleted = true },
        new Booking { BookingId = 2, UserId = 3, RouteId = 2, BookingDate = new DateTime(2025, 8, 26, 11, 30, 0), NoOfSeats = 2, TotalFare = 1600.00m, Status = "Booked", IsDeleted = false },
        new Booking { BookingId = 3, UserId = 3, RouteId = 2, BookingDate = new DateTime(2025, 8, 24, 12, 0, 0), NoOfSeats = 2, TotalFare = 1600.00m, Status = "Booked", IsDeleted = false },
        new Booking { BookingId = 4, UserId = 4, RouteId = 3, BookingDate = new DateTime(2025, 8, 23, 13, 0, 0), NoOfSeats = 3, TotalFare = 1800.00m, Status = "Cancelled", IsDeleted = true },
        new Booking { BookingId = 5, UserId = 4, RouteId = 4, BookingDate = new DateTime(2025, 8, 22, 14, 0, 0), NoOfSeats = 1, TotalFare = 800.00m, Status = "Booked", IsDeleted = false },
        new Booking { BookingId = 6, UserId = 5, RouteId = 5, BookingDate = new DateTime(2025, 8, 22, 15, 0, 0), NoOfSeats = 2, TotalFare = 3600.00m, Status = "Cancelled", IsDeleted = true },
        new Booking { BookingId = 7, UserId = 5, RouteId = 6, BookingDate = new DateTime(2025, 8, 26, 16, 0, 0), NoOfSeats = 1, TotalFare = 2800.00m, Status = "Booked", IsDeleted = false },
        new Booking { BookingId = 8, UserId = 1, RouteId = 7, BookingDate = new DateTime(2025, 8, 20, 10, 0, 0), NoOfSeats = 3, TotalFare = 3700.00m, Status = "Booked", IsDeleted = false },
        new Booking { BookingId = 9, UserId = 2, RouteId = 8, BookingDate = new DateTime(2025, 8, 21, 11, 0, 0), NoOfSeats = 2, TotalFare = 2200.00m, Status = "Cancelled", IsDeleted = true },
        new Booking { BookingId = 10, UserId = 3, RouteId = 9, BookingDate = new DateTime(2025, 8, 22, 12, 30, 0), NoOfSeats = 1, TotalFare = 700.00m, Status = "Booked", IsDeleted = false }

    );
            modelBuilder.Entity<Payment>().HasData(
     new Payment { PaymentId = 1, BookingId = 1, Amount = 1500.00m, PaymentMethod = "Credit Card", PaymentDate = new DateTime(2025, 8, 9, 10, 0, 0), PaymentStatus = "Completed", UserId = 3 },
     new Payment { PaymentId = 2, BookingId = 2, Amount = 1600.00m, PaymentMethod = "UPI", PaymentDate = new DateTime(2025, 8, 9, 11, 30, 0), PaymentStatus = "Completed", UserId = 3 },
     new Payment { PaymentId = 3, BookingId = 3, Amount = 1600.00m, PaymentMethod = "Credit Card", PaymentDate = new DateTime(2025, 9, 26, 12, 0, 0), PaymentStatus = "Completed", UserId = 3 },
     new Payment { PaymentId = 4, BookingId = 4, Amount = 1800.00m, PaymentMethod = "UPI", PaymentDate = new DateTime(2025, 8, 23, 13, 0, 0), PaymentStatus = "Completed", UserId = 4 },
     new Payment { PaymentId = 5, BookingId = 5, Amount = 800.00m, PaymentMethod = "Credit Card", PaymentDate = new DateTime(2025, 8, 26, 14, 0, 0), PaymentStatus = "Completed", UserId = 4 },
     new Payment { PaymentId = 6, BookingId = 6, Amount = 3600.00m, PaymentMethod = "Debit Card", PaymentDate = new DateTime(2025, 9, 26, 15, 0, 0), PaymentStatus = "Completed", UserId = 5 },
     new Payment { PaymentId = 7, BookingId = 7, Amount = 2800.00m, PaymentMethod = "UPI", PaymentDate = new DateTime(2025, 9, 26, 16, 0, 0), PaymentStatus = "Completed", UserId = 5 },
     new Payment { PaymentId = 8, BookingId = 8, Amount = 800.00m, PaymentMethod = "Net Banking", PaymentDate = new DateTime(2025, 8, 10, 10, 0, 0), PaymentStatus = "Completed", UserId = 1 },
     new Payment { PaymentId = 9, BookingId = 9, Amount = 1200.00m, PaymentMethod = "Credit Card", PaymentDate = new DateTime(2025, 8, 11, 11, 0, 0), PaymentStatus = "Completed", UserId = 2 },
     new Payment { PaymentId = 10, BookingId = 10, Amount = 1600.00m, PaymentMethod = "Debit Card", PaymentDate = new DateTime(2025, 8, 12, 12, 0, 0), PaymentStatus = "Completed", UserId = 3 }

             );
            base.OnModelCreating(modelBuilder);
        }

    }
}
