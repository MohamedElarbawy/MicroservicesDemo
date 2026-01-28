using FastEndpoints;
using MicroservicesDemo.AuthService.Services;
using MicroservicesDemo.AuthService.Validators;
using MicroservicesDemo.Shared.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroservicesDemo.AuthService.Endpoints.Auth;

/// <summary>
/// POST /api/auth/register - User registration endpoint
/// </summary>
public class RegisterEndpoint : Endpoint<RegisterRequest, Results<Ok<ApiResponse<UserDto>>, BadRequest<ApiResponse<UserDto>>>>
{
    private readonly IAuthService _authService;
    private readonly ILogger<RegisterEndpoint> _logger;

    public RegisterEndpoint(IAuthService authService, ILogger<RegisterEndpoint> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    public override void Configure()
    {
        Post("/api/auth/register");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Register a new user";
            s.Description = "Creates a new user account with username, email, and password";
            s.Responses[200] = "User registered successfully";
            s.Responses[400] = "Invalid request or user already exists";
        });
    }

    public override async Task<Results<Ok<ApiResponse<UserDto>>, BadRequest<ApiResponse<UserDto>>>> ExecuteAsync(
        RegisterRequest req, CancellationToken ct)
    {
        var validator = new RegisterRequestValidator();
        var validationResult = await validator.ValidateAsync(req, ct);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return TypedResults.BadRequest(ApiResponse<UserDto>.ErrorResponse("Validation failed", errors));
        }

        var result = await _authService.RegisterAsync(req);

        if (!result.Success)
        {
            return TypedResults.BadRequest(result);
        }

        return TypedResults.Ok(result);
    }
}
