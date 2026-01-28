using FastEndpoints;
using MicroservicesDemo.OrderService.Services;
using MicroservicesDemo.OrderService.Validators;
using MicroservicesDemo.Shared.DTOs;
using MicroservicesDemo.Shared.Constants;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroservicesDemo.OrderService.Endpoints.Orders;

/// <summary>
/// POST /api/orders - Create a new order
/// </summary>
public class CreateOrderEndpoint : Endpoint<CreateOrderRequest, Results<Ok<ApiResponse<OrderDto>>, BadRequest<ApiResponse<OrderDto>>, UnauthorizedHttpResult>>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<CreateOrderEndpoint> _logger;

    public CreateOrderEndpoint(IOrderService orderService, ILogger<CreateOrderEndpoint> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public override void Configure()
    {
        Post("/api/orders");
        Summary(s =>
        {
            s.Summary = "Create a new order";
            s.Description = "Creates a new order for the authenticated user";
            s.Responses[200] = "Order created successfully";
            s.Responses[400] = "Invalid request";
            s.Responses[401] = "Unauthorized";
        });
    }

    public override async Task<Results<Ok<ApiResponse<OrderDto>>, BadRequest<ApiResponse<OrderDto>>, UnauthorizedHttpResult>> ExecuteAsync(
        CreateOrderRequest req, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(JwtConstants.UserIdClaim);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        var validator = new CreateOrderValidator();
        var validationResult = await validator.ValidateAsync(req, ct);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return TypedResults.BadRequest(ApiResponse<OrderDto>.ErrorResponse("Validation failed", errors));
        }

        var result = await _orderService.CreateOrderAsync(req, userId);

        if (!result.Success)
        {
            return TypedResults.BadRequest(result);
        }

        return TypedResults.Ok(result);
    }
}
