using System.Net.Http.Json;
using System.Text.Json;
using MicroservicesDemo.Shared.DTOs;

namespace MicroservicesDemo.OrderService.Services;

/// <summary>
/// HTTP client for AuthService with resilience patterns
/// </summary>
public class AuthServiceClient : IAuthServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthServiceClient> _logger;
    private readonly string _authServiceBaseUrl;

    public AuthServiceClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<AuthServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _authServiceBaseUrl = configuration["Services:AuthService:BaseUrl"] 
            ?? "http://localhost:5001";
    }

    public async Task<ApiResponse<ValidateTokenResponse>> ValidateTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"{_authServiceBaseUrl}/api/auth/validate", cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AuthService validation failed with status: {StatusCode}", response.StatusCode);
                return ApiResponse<ValidateTokenResponse>.ErrorResponse("Token validation failed");
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<ApiResponse<ValidateTokenResponse>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result ?? ApiResponse<ValidateTokenResponse>.ErrorResponse("Invalid response from AuthService");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling AuthService for token validation");
            return ApiResponse<ValidateTokenResponse>.ErrorResponse("Error validating token");
        }
    }

    public async Task<ApiResponse<UserDto>> GetUserAsync(Guid userId, string token, CancellationToken cancellationToken = default)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"{_authServiceBaseUrl}/api/auth/user/{userId}", cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AuthService GetUser failed with status: {StatusCode}", response.StatusCode);
                return ApiResponse<UserDto>.ErrorResponse("Failed to retrieve user");
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<ApiResponse<UserDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result ?? ApiResponse<UserDto>.ErrorResponse("Invalid response from AuthService");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling AuthService for user retrieval");
            return ApiResponse<UserDto>.ErrorResponse("Error retrieving user");
        }
    }
}
