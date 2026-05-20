using System.ComponentModel;

namespace Reddish.Application.DTOs.Auth
{
    public class LoginRequest
    {
        [DefaultValue("test@test.com")]
        public string Email { get; set; } = null!;
        [DefaultValue("123456")]
        public string Password { get; set; } = null!;
    }
}