namespace FastxWebApi.Models.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Gender { get; set; }
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }

        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty; // comes from Role.RoleName
    }
}
