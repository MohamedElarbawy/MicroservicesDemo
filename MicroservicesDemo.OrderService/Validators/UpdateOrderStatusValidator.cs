using FluentValidation;
using MicroservicesDemo.Shared.DTOs;

namespace MicroservicesDemo.OrderService.Validators;

/// <summary>
/// FluentValidation validator for UpdateOrderStatusRequest
/// </summary>
public class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(status => new[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" }.Contains(status))
            .WithMessage("Status must be one of: Pending, Processing, Shipped, Delivered, Cancelled");
    }
}
