using MicroservicesDemo.Shared.DTOs;

namespace MicroservicesDemo.OrderService.Services;

/// <summary>
/// HTTP client interface for AuthService communication
/// </summary>
public interface IAuthServiceClient
{
    Task<ApiResponse<ValidateTokenResponse>> ValidateTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<ApiResponse<UserDto>> GetUserAsync(Guid userId, string token, CancellationToken cancellationToken = default);
}
