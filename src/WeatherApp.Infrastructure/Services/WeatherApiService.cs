using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WeatherApp.Application.DTOs;
using WeatherApp.Application.Interfaces;

namespace WeatherApp.Infrastructure.Services;

public class WeatherApiService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<WeatherApiService> _logger;

    public WeatherApiService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<WeatherApiService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<WeatherResponseDto> GetWeatherDataAsync(CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["WeatherApi:ApiKey"];
        var city = _configuration["WeatherApi:City"];
        var lang = _configuration["WeatherApi:DefaultLanguage"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new WeatherApiException("API key is not configured", HttpStatusCode.Unauthorized);
        }

        var url = $"forecast.json?key={apiKey}&q={WebUtility.UrlEncode(city)}&days=3&lang={lang}&aqi=yes&alerts=yes";

        _logger.LogInformation("Fetching weather data for {City}", city);

        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new WeatherApiException(
                    $"API request failed with status {response.StatusCode}",
                    response.StatusCode);
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var apiResponse = JsonSerializer.Deserialize<WeatherApiResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (apiResponse == null)
            {
                throw new WeatherApiException("Failed to deserialize API response", HttpStatusCode.InternalServerError);
            }

            _logger.LogInformation("Successfully fetched weather data for {City}", city);

            return WeatherApiMappingProfile.MapToDto(apiResponse);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Weather data request was cancelled");
            throw;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request failed");
            throw;
        }
    }
}
