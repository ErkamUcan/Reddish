using Reddish.Domain.Common;

namespace Reddish.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string Role { get; set; } = "User";
        public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    }
}