using FastEndpoints;
using MicroservicesDemo.OrderService.Services;
using MicroservicesDemo.Shared.DTOs;
using MicroservicesDemo.Shared.Constants;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroservicesDemo.OrderService.Endpoints.Orders;

/// <summary>
/// GET /api/orders/{id} - Get order by ID
/// </summary>
public class GetOrderByIdEndpoint : Endpoint<GetOrderByIdRequest, Results<Ok<ApiResponse<OrderDto>>, NotFound<ApiResponse<OrderDto>>, UnauthorizedHttpResult>>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<GetOrderByIdEndpoint> _logger;

    public GetOrderByIdEndpoint(IOrderService orderService, ILogger<GetOrderByIdEndpoint> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/api/orders/{id}");
        Summary(s =>
        {
            s.Summary = "Get order by ID";
            s.Description = "Retrieves a specific order by ID for the authenticated user";
            s.Responses[200] = "Order found";
            s.Responses[401] = "Unauthorized";
            s.Responses[404] = "Order not found";
        });
    }

    public override async Task<Results<Ok<ApiResponse<OrderDto>>, NotFound<ApiResponse<OrderDto>>, UnauthorizedHttpResult>> ExecuteAsync(
        GetOrderByIdRequest req, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(JwtConstants.UserIdClaim);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        if (!Guid.TryParse(Route<string>("id"), out var orderId))
        {
            return TypedResults.NotFound(ApiResponse<OrderDto>.ErrorResponse("Invalid order ID"));
        }

        var result = await _orderService.GetOrderByIdAsync(orderId, userId);

        if (!result.Success)
        {
            return TypedResults.NotFound(result);
        }

        return TypedResults.Ok(result);
    }
}

/// <summary>
/// Request model for GetOrderByIdEndpoint
/// </summary>
public class GetOrderByIdRequest
{
    public Guid Id { get; set; }
}
