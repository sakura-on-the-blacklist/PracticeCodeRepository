using System.ComponentModel.DataAnnotations;

namespace PracticeCode.Models
{
    public class CreateUserDto
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;
        [Required, EmailAddress, MaxLength(50)]
        public string Email { get; set; } = null!;

        public bool? IsFemale { get; set; }

        public DateTime? Birthday { get; set; }
    }
}