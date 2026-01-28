using FluentValidation;
using MicroservicesDemo.Shared.DTOs;

namespace MicroservicesDemo.AuthService.Validators;

/// <summary>
/// FluentValidation validator for LoginRequest
/// </summary>
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
