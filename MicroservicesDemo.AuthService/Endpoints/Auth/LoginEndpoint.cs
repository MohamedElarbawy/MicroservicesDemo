using FastEndpoints;
using MicroservicesDemo.AuthService.Services;
using MicroservicesDemo.AuthService.Validators;
using MicroservicesDemo.Shared.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroservicesDemo.AuthService.Endpoints.Auth;

/// <summary>
/// POST /api/auth/login - User login endpoint
/// </summary>
public class LoginEndpoint : Endpoint<LoginRequest, Results<Ok<ApiResponse<LoginResponse>>, BadRequest<ApiResponse<LoginResponse>>, UnauthorizedHttpResult>>
{
    private readonly IAuthService _authService;
    private readonly ILogger<LoginEndpoint> _logger;

    public LoginEndpoint(IAuthService authService, ILogger<LoginEndpoint> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    public override void Configure()
    {
        Post("/api/auth/login");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "User login";
            s.Description = "Authenticates a user and returns a JWT token";
            s.Responses[200] = "Login successful, returns JWT token";
            s.Responses[400] = "Invalid request";
            s.Responses[401] = "Invalid credentials";
        });
    }

    public override async Task<Results<Ok<ApiResponse<LoginResponse>>, BadRequest<ApiResponse<LoginResponse>>, UnauthorizedHttpResult>> ExecuteAsync(
        LoginRequest req, CancellationToken ct)
    {
        var validator = new LoginRequestValidator();
        var validationResult = await validator.ValidateAsync(req, ct);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return TypedResults.BadRequest(ApiResponse<LoginResponse>.ErrorResponse("Validation failed", errors));
        }

        var result = await _authService.LoginAsync(req);

        if (!result.Success)
        {
            return TypedResults.Unauthorized();
        }

        return TypedResults.Ok(result);
    }
}
