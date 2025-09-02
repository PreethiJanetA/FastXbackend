namespace FastxWebApi.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public byte[]? Password { get; set; }
        public byte[]? HashKey { get; set; }
        public string? Gender { get; set; }
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }
        public int RoleId { get; set; }
        public Role? Role { get; set; }
        public int? BusId { get; set; }
        public ICollection<Bus>? Bus { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<Refund>? ProcessedRefunds { get; set; }
    }
}
