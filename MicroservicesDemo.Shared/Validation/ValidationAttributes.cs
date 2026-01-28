using System.ComponentModel.DataAnnotations;

namespace MicroservicesDemo.Shared.Validation;

/// <summary>
/// Custom validation attribute for password strength
/// </summary>
public class PasswordStrengthAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is not string password)
            return false;

        // Minimum 8 characters, at least one letter and one number
        return password.Length >= 8 
            && password.Any(char.IsLetter) 
            && password.Any(char.IsDigit);
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} must be at least 8 characters long and contain at least one letter and one number.";
    }
}
