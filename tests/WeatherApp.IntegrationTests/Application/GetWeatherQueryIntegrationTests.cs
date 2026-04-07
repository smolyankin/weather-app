using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Moq;
using WeatherApp.Application.DTOs;

namespace WeatherApp.IntegrationTests.Application;

public class GetWeatherQueryIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public GetWeatherQueryIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWeather_ShouldReturn200WithWeatherData_WhenServiceReturnsData()
    {
        // Arrange
        var weatherData = new WeatherResponseDto
        {
            CurrentWeather = new CurrentWeatherDto
            {
                City = "Москва",
                TemperatureCelsius = 22.5,
                Condition = "Ясно",
                IconUrl = "https://example.com/icon.png",
                LastUpdated = DateTime.UtcNow
            },
            HourlyForecast =
            [
                new() { Time = DateTime.Now.AddHours(1), TemperatureCelsius = 23.0, Condition = "Ясно", IconUrl = "icon1.png" },
                new() { Time = DateTime.Now.AddHours(2), TemperatureCelsius = 23.5, Condition = "Облачно", IconUrl = "icon2.png" }
            ],
            DailyForecast =
            [
                new() { Date = DateTime.Now.AddDays(1), DayOfWeek = "Пятница", MaxTemperatureCelsius = 25.0, Condition = "Ясно", IconUrl = "icon3.png" }
            ]
        };

        _factory.MockWeatherService
            .Setup(x => x.GetWeatherDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(weatherData);

        // Act
        var response = await _client.GetAsync("/api/weather");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");

        var result = await response.Content.ReadFromJsonAsync<WeatherResponseDto>();
        result.Should().NotBeNull();
        result!.CurrentWeather.Should().NotBeNull();
        result.CurrentWeather!.City.Should().Be("Москва");
        result.CurrentWeather.TemperatureCelsius.Should().Be(22.5);
        result.HourlyForecast.Should().HaveCount(2);
        result.DailyForecast.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetWeather_ShouldReturn200WithEmptyData_WhenServiceReturnsEmptyResponse()
    {
        // Arrange
        var emptyData = new WeatherResponseDto
        {
            CurrentWeather = null,
            HourlyForecast = [],
            DailyForecast = []
        };

        _factory.MockWeatherService
            .Setup(x => x.GetWeatherDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyData);

        // Act
        var response = await _client.GetAsync("/api/weather");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<WeatherResponseDto>();
        result.Should().NotBeNull();
        result!.CurrentWeather.Should().BeNull();
        result.HourlyForecast.Should().BeEmpty();
        result.DailyForecast.Should().BeEmpty();
    }

    [Fact]
    public async Task GetWeather_ShouldReturn500_WhenServiceThrowsException()
    {
        // Arrange
        _factory.MockWeatherService
            .Setup(x => x.GetWeatherDataAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Weather API service unavailable"));

        // Act
        var response = await _client.GetAsync("/api/weather");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);

        var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        errorResponse.Should().NotBeNull();
        errorResponse!.Error.Should().Be("Failed to retrieve weather data");
    }

    [Fact]
    public async Task GetWeather_ShouldReturnJsonContentType()
    {
        // Arrange
        _factory.MockWeatherService
            .Setup(x => x.GetWeatherDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WeatherResponseDto());

        // Act
        var response = await _client.GetAsync("/api/weather");

        // Assert
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
    }

    private class ErrorResponse
    {
        public string Error { get; set; } = string.Empty;
    }
}
