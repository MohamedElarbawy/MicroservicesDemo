using MicroservicesDemo.Shared.DTOs;

namespace MicroservicesDemo.AuthService.Services;

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthService
{
    Task<ApiResponse<UserDto>> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
    Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid userId);
    Task<ApiResponse<ValidateTokenResponse>> ValidateTokenAsync(string token);
}
