using System.ComponentModel.DataAnnotations;
using PracticeCode.Validators;

namespace PracticeCode.Models
{
    public class SignupDto
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;
        [Required, EmailAddress, MaxLength(50)]
        public string Email { get; set; } = null!;

        [Required, StrongPassword]
        public string Password { get; set; } = null!;

        public bool? IsFemale { get; set; }

        public DateTime? Birthday { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

}