namespace FastxWebApi.Models.DTOs
{
    public class UpdateUserDTO
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }
        public int RoleId { get; set; }
    }
}
