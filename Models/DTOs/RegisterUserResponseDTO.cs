namespace FastxWebApi.Models.DTOs
{
    public class RegisterUserResponseDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public int BusId { get; set; }

        public int RoleId { get; set; }
    }
}
