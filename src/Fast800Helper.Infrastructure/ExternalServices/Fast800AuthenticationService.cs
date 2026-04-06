using System.Net.Http.Json;
using System.Text.Json;
using Fast800Helper.Core.Models;
using Microsoft.Extensions.Logging;

namespace Fast800Helper.Infrastructure.ExternalServices;

/// <summary>
/// Service for managing authentication with Fast 800 API using credential-based authentication
/// Handles token acquisition (via username/password), token refresh, and token validation
/// Credentials are exchanged for access tokens that are automatically managed
/// </summary>
public interface IAuthenticationService
{
    Task<AuthenticationResponse> AuthenticateAsync(string email, string password);
    Task<AuthenticationResponse> RefreshTokenAsync(string refreshToken);
    Task<bool> ValidateTokenAsync(string accessToken);
    Task RevokeTokenAsync(string accessToken);
}

public class Fast800AuthenticationService(HttpClient httpClient, ILogger<Fast800AuthenticationService> logger) : IAuthenticationService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<Fast800AuthenticationService> _logger = logger;
    private const string BaseUrl = "https://api.fast800.com";

    public async Task<AuthenticationResponse> AuthenticateAsync(string email, string password)
    {
        try
        {
            var request = new
            {
                email,
                password
            };

            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/auth/login", request);
            response.EnsureSuccessStatusCode();

            var result = await JsonSerializer.DeserializeAsync<AuthenticationResponse>(
                await response.Content.ReadAsStreamAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            _logger.LogInformation("Successfully authenticated user: {Email}", email);
            return result ?? throw new InvalidOperationException("Failed to parse authentication response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Authentication failed for user: {Email}", email);
            throw;
        }
    }

    public async Task<AuthenticationResponse> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            var request = new { refresh_token = refreshToken };
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/auth/refresh", request);
            response.EnsureSuccessStatusCode();

            var result = await JsonSerializer.DeserializeAsync<AuthenticationResponse>(
                await response.Content.ReadAsStreamAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            _logger.LogInformation("Token refreshed successfully");
            return result ?? throw new InvalidOperationException("Failed to parse token refresh response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token refresh failed");
            throw;
        }
    }

    public async Task<bool> ValidateTokenAsync(string accessToken)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/auth/validate");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token validation failed");
            return false;
        }
    }

    public async Task RevokeTokenAsync(string accessToken)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/auth/revoke");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            _logger.LogInformation("Token revoked successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token revocation failed");
        }
    }
}
