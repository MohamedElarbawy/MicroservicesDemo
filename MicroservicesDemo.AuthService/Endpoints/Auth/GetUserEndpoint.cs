using FastEndpoints;
using MicroservicesDemo.AuthService.Services;
using MicroservicesDemo.Shared.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace MicroservicesDemo.AuthService.Endpoints.Auth;

/// <summary>
/// GET /api/auth/user/{id} - Get user details endpoint (requires authentication)
/// </summary>
public class GetUserEndpoint : Endpoint<GetUserRequest, Results<Ok<ApiResponse<UserDto>>, NotFound<ApiResponse<UserDto>>, UnauthorizedHttpResult>>
{
    private readonly IAuthService _authService;
    private readonly ILogger<GetUserEndpoint> _logger;

    public GetUserEndpoint(IAuthService authService, ILogger<GetUserEndpoint> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/api/auth/user/{id}");
        Summary(s =>
        {
            s.Summary = "Get user details";
            s.Description = "Retrieves user information by ID (requires authentication)";
            s.Responses[200] = "User found";
            s.Responses[401] = "Unauthorized";
            s.Responses[404] = "User not found";
        });
    }

    public override async Task<Results<Ok<ApiResponse<UserDto>>, NotFound<ApiResponse<UserDto>>, UnauthorizedHttpResult>> ExecuteAsync(
        GetUserRequest req, CancellationToken ct)
    {
        // Check authentication
        var userIdClaim = User.FindFirst(Shared.Constants.JwtConstants.UserIdClaim);
        if (userIdClaim == null)
        {
            return TypedResults.Unauthorized();
        }

        // Extract ID from route
        var routeId = Route<string>("id");
        if (!Guid.TryParse(routeId, out var userId))
        {
            return TypedResults.NotFound(ApiResponse<UserDto>.ErrorResponse("Invalid user ID"));
        }

        var result = await _authService.GetUserByIdAsync(userId);

        if (!result.Success)
        {
            return TypedResults.NotFound(result);
        }

        return TypedResults.Ok(result);
    }
}

/// <summary>
/// Request model for GetUserEndpoint
/// </summary>
public class GetUserRequest
{
    public Guid Id { get; set; }
}
