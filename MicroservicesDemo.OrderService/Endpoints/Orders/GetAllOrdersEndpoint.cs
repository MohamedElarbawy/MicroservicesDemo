using FastEndpoints;
using MicroservicesDemo.OrderService.Services;
using MicroservicesDemo.Shared.DTOs;
using MicroservicesDemo.Shared.Constants;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroservicesDemo.OrderService.Endpoints.Orders;

/// <summary>
/// GET /api/orders - Get all orders for authenticated user
/// </summary>
public class GetAllOrdersEndpoint : Endpoint<EmptyRequest, Results<Ok<ApiResponse<List<OrderDto>>>, UnauthorizedHttpResult>>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<GetAllOrdersEndpoint> _logger;

    public GetAllOrdersEndpoint(IOrderService orderService, ILogger<GetAllOrdersEndpoint> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/api/orders");
        Summary(s =>
        {
            s.Summary = "Get all orders";
            s.Description = "Retrieves all orders for the authenticated user";
            s.Responses[200] = "Orders retrieved successfully";
            s.Responses[401] = "Unauthorized";
        });
    }

    public override async Task<Results<Ok<ApiResponse<List<OrderDto>>>, UnauthorizedHttpResult>> ExecuteAsync(
        EmptyRequest req, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(JwtConstants.UserIdClaim);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        var result = await _orderService.GetAllOrdersAsync(userId);
        return TypedResults.Ok(result);
    }
}
