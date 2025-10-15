using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PracticeCode.Validators
{
    public class StrongPasswordAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var password = value as string;
            if (string.IsNullOrWhiteSpace(password))
                return new ValidationResult("Password is required!");

            var regex = new Regex(@"^(?=.*[a-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$");

            if (!regex.IsMatch(password))
                return new ValidationResult("Password must be strong (include upper, lower case, number, special character)");

            return ValidationResult.Success;
        }
    }
}