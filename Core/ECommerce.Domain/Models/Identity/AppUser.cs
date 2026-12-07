using System;

namespace ECommerce.Domain.Models.Identity
{
    /// <summary>
    /// A registered customer. Passwords are stored as a PBKDF2 hash plus its salt,
    /// never in plain text.
    /// </summary>
    public class AppUser : BaseEntity<int>
    {
        public string DisplayName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string PasswordSalt { get; set; } = null!;
        public string Role { get; set; } = "Customer";
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
