using FastEndpoints;
using MicroservicesDemo.AuthService.Services;
using MicroservicesDemo.Shared.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroservicesDemo.AuthService.Endpoints.Auth;

/// <summary>
/// GET /api/auth/validate - Token validation endpoint
/// </summary>
public class ValidateEndpoint : Endpoint<EmptyRequest, Results<Ok<ApiResponse<ValidateTokenResponse>>, BadRequest<ApiResponse<ValidateTokenResponse>>>>
{
    private readonly IAuthService _authService;
    private readonly ILogger<ValidateEndpoint> _logger;

    public ValidateEndpoint(IAuthService authService, ILogger<ValidateEndpoint> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/api/auth/validate");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Validate JWT token";
            s.Description = "Validates a JWT token and returns user information";
            s.Responses[200] = "Token is valid";
            s.Responses[400] = "Invalid token";
        });
    }

    public override async Task<Results<Ok<ApiResponse<ValidateTokenResponse>>, BadRequest<ApiResponse<ValidateTokenResponse>>>> ExecuteAsync(
        EmptyRequest req, CancellationToken ct)
    {
        var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

        if (string.IsNullOrEmpty(token))
        {
            return TypedResults.BadRequest(ApiResponse<ValidateTokenResponse>.ErrorResponse("Token is required"));
        }

        var result = await _authService.ValidateTokenAsync(token);

        if (!result.Success)
        {
            return TypedResults.BadRequest(result);
        }

        return TypedResults.Ok(result);
    }
}
