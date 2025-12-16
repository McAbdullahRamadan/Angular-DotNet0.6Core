using System.ComponentModel.DataAnnotations;

namespace UserApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? lastName { get; set; }
        public string? Username { get; set; }
        public string? Token { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }

        public string? Email { get; set; }
        public string? RefreshTokenTime { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public string? ResetPasswordToken { get; set; }
        public DateTime ResetPasswordExpiry { get; set; }

    }
}
