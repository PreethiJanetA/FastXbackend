namespace FastxWebApi.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public ICollection<User>? User { get; set; }
    }
}
