using System.ComponentModel.DataAnnotations;

namespace PracticeCode.Models
{
    public class CreateUserDto
    {

        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}