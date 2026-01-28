using FastEndpoints;
using MicroservicesDemo.OrderService.Services;
using MicroservicesDemo.OrderService.Validators;
using MicroservicesDemo.Shared.DTOs;
using MicroservicesDemo.Shared.Constants;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroservicesDemo.OrderService.Endpoints.Orders;

/// <summary>
/// PUT /api/orders/{id}/status - Update order status
/// </summary>
public class UpdateOrderStatusEndpoint : Endpoint<UpdateOrderStatusRequest, Results<Ok<ApiResponse<OrderDto>>, BadRequest<ApiResponse<OrderDto>>, NotFound<ApiResponse<OrderDto>>, UnauthorizedHttpResult>>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<UpdateOrderStatusEndpoint> _logger;

    public UpdateOrderStatusEndpoint(IOrderService orderService, ILogger<UpdateOrderStatusEndpoint> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public override void Configure()
    {
        Put("/api/orders/{id}/status");
        Summary(s =>
        {
            s.Summary = "Update order status";
            s.Description = "Updates the status of an existing order";
            s.Responses[200] = "Order status updated successfully";
            s.Responses[400] = "Invalid request";
            s.Responses[401] = "Unauthorized";
            s.Responses[404] = "Order not found";
        });
    }

    public override async Task<Results<Ok<ApiResponse<OrderDto>>, BadRequest<ApiResponse<OrderDto>>, NotFound<ApiResponse<OrderDto>>, UnauthorizedHttpResult>> ExecuteAsync(
        UpdateOrderStatusRequest req, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(JwtConstants.UserIdClaim);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        if (!Guid.TryParse(Route<string>("id"), out var orderId))
        {
            return TypedResults.BadRequest(ApiResponse<OrderDto>.ErrorResponse("Invalid order ID"));
        }

        var validator = new UpdateOrderStatusValidator();
        var validationResult = await validator.ValidateAsync(req, ct);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return TypedResults.BadRequest(ApiResponse<OrderDto>.ErrorResponse("Validation failed", errors));
        }

        var result = await _orderService.UpdateOrderStatusAsync(orderId, req.Status, userId);

        if (!result.Success)
        {
            return TypedResults.NotFound(result);
        }

        return TypedResults.Ok(result);
    }
}
