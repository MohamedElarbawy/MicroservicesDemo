using Microsoft.EntityFrameworkCore;
using MicroservicesDemo.AuthService.Data;
using MicroservicesDemo.AuthService.Entities;
using MicroservicesDemo.AuthService.Services;
using MicroservicesDemo.Shared.DTOs;
using BCrypt.Net;

namespace MicroservicesDemo.AuthService.Services;

/// <summary>
/// Authentication business logic service
/// </summary>
public class AuthService : IAuthService
{
    private readonly AuthDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AuthDbContext context,
        IJwtService jwtService,
        ILogger<AuthService> logger)
    {
        _context = context;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<ApiResponse<UserDto>> RegisterAsync(RegisterRequest request)
    {
        try
        {
            // Check if user already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username || u.Email == request.Email);

            if (existingUser != null)
            {
                return ApiResponse<UserDto>.ErrorResponse(
                    "User with this username or email already exists");
            }

            // Create new user
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User registered successfully: {Username}", user.Username);

            return ApiResponse<UserDto>.SuccessResponse(new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            }, "User registered successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user: {Username}", request.Username);
            return ApiResponse<UserDto>.ErrorResponse("An error occurred while registering the user");
        }
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid login attempt for username: {Username}", request.Username);
                return ApiResponse<LoginResponse>.ErrorResponse("Invalid username or password");
            }

            var token = _jwtService.GenerateToken(user.Id, user.Username);
            var expiresAt = DateTime.UtcNow.AddMinutes(60); // Token expiration

            _logger.LogInformation("User logged in successfully: {Username}", user.Username);

            return ApiResponse<LoginResponse>.SuccessResponse(new LoginResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt
                }
            }, "Login successful");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for username: {Username}", request.Username);
            return ApiResponse<LoginResponse>.ErrorResponse("An error occurred during login");
        }
    }

    public async Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            return ApiResponse<UserDto>.SuccessResponse(new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user: {UserId}", userId);
            return ApiResponse<UserDto>.ErrorResponse("An error occurred while retrieving the user");
        }
    }

    public Task<ApiResponse<ValidateTokenResponse>> ValidateTokenAsync(string token)
    {
        var principal = _jwtService.ValidateToken(token);

        if (principal == null)
        {
            return Task.FromResult(ApiResponse<ValidateTokenResponse>.ErrorResponse("Invalid token"));
        }

        var userIdClaim = principal.FindFirst(Shared.Constants.JwtConstants.UserIdClaim);
        var usernameClaim = principal.FindFirst(Shared.Constants.JwtConstants.UsernameClaim);

        if (userIdClaim == null || usernameClaim == null)
        {
            return Task.FromResult(ApiResponse<ValidateTokenResponse>.ErrorResponse("Invalid token claims"));
        }

        return Task.FromResult(ApiResponse<ValidateTokenResponse>.SuccessResponse(new ValidateTokenResponse
        {
            IsValid = true,
            UserId = Guid.Parse(userIdClaim.Value),
            Username = usernameClaim.Value
        }));
    }
}
