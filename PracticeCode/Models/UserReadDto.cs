using System.ComponentModel.DataAnnotations;
using PracticeCode.Validators;

namespace PracticeCode.Models
{
     public class UserReadDto
{
    public string UserId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public bool? IsFemale { get; set; }
    public DateTime? Birthday { get; set; }
    public string Role { get; set; } = "User";
}


}