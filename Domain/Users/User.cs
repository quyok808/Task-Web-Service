using Domain.Base;

namespace Domain.Users
{
    public class User : BaseEntity
    {
        public Guid UserId { get; set; }
        public required string Username { get; set; }
        public string? Email { get; set; }
        public required string PasswordHash { get; set; }
        public string? Status { get; set; }
    }
}
