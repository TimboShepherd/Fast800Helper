using System.Text.Json;
using Fast800Helper.Core.Models;
using Microsoft.Extensions.Logging;

namespace Fast800Helper.Infrastructure.ExternalServices;

/// <summary>
/// Service for fetching nutrition and profile data from Fast 800 API
/// Handles data synchronization and caching
/// </summary>
public interface IFast800ApiService
{
    Task<Fast800UserProfile> GetUserProfileAsync(string accessToken);
    Task<List<Fast800DailyData>> GetDailyDataRangeAsync(string accessToken, DateTime startDate, DateTime endDate);
    Task<Fast800DailyData?> GetDailyDataAsync(string accessToken, DateTime date);
}

public class Fast800ApiService(HttpClient httpClient, ILogger<Fast800ApiService> logger) : IFast800ApiService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<Fast800ApiService> _logger = logger;
    private const string BaseUrl = "https://app.thefast800.com/";

    public async Task<Fast800UserProfile> GetUserProfileAsync(string accessToken)
    {
        try
        {
            var request = CreateAuthorizedRequest(HttpMethod.Get, $"{BaseUrl}/user/profile", accessToken);
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await JsonSerializer.DeserializeAsync<Fast800UserProfile>(
                await response.Content.ReadAsStreamAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            _logger.LogInformation("Successfully retrieved user profile");
            return result ?? throw new InvalidOperationException("Failed to parse user profile response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve user profile");
            throw;
        }
    }

    public async Task<List<Fast800DailyData>> GetDailyDataRangeAsync(string accessToken, DateTime startDate, DateTime endDate)
    {
        try
        {
            var url = $"{BaseUrl}/nutrition/daily?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";
            var request = CreateAuthorizedRequest(HttpMethod.Get, url, accessToken);
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await JsonSerializer.DeserializeAsync<List<Fast800DailyData>>(
                await response.Content.ReadAsStreamAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            _logger.LogInformation("Successfully retrieved daily data for range {StartDate} to {EndDate}", startDate, endDate);
            return result ?? throw new InvalidOperationException("Failed to parse daily data response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve daily data range");
            throw;
        }
    }

    public async Task<Fast800DailyData?> GetDailyDataAsync(string accessToken, DateTime date)
    {
        try
        {
            var url = $"{BaseUrl}/nutrition/daily/{date:yyyy-MM-dd}";
            var request = CreateAuthorizedRequest(HttpMethod.Get, url, accessToken);
            var response = await _httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            var result = await JsonSerializer.DeserializeAsync<Fast800DailyData>(
                await response.Content.ReadAsStreamAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            _logger.LogInformation("Successfully retrieved daily data for {Date}", date);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve daily data for {Date}", date);
            throw;
        }
    }

    private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string url, string accessToken)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        return request;
    }
}
