using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using WeatherApp.Application.DTOs;
using WeatherApp.Application.Interfaces;
using WeatherApp.Application.Queries.GetWeather;

namespace WeatherApp.UnitTests.Queries.GetWeather;

public class GetWeatherQueryHandlerTests
{
    private readonly Mock<IWeatherService> _mockWeatherService;
    private readonly Mock<ILogger<GetWeatherQueryHandler>> _mockLogger;
    private readonly GetWeatherQueryHandler _handler;

    public GetWeatherQueryHandlerTests()
    {
        _mockWeatherService = new Mock<IWeatherService>();
        _mockLogger = new Mock<ILogger<GetWeatherQueryHandler>>();
        _handler = new GetWeatherQueryHandler(_mockWeatherService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnWeatherData_WhenServiceReturnsValidData()
    {
        // Arrange
        var expectedWeatherData = new WeatherResponseDto
        {
            CurrentWeather = new CurrentWeatherDto
            {
                City = "Москва",
                TemperatureCelsius = 15.5,
                Condition = "Переменная облачность",
                IconUrl = "https://example.com/icon.png",
                LastUpdated = DateTime.UtcNow
            },
            HourlyForecast =
            [
                new() { Time = DateTime.Now.AddHours(1), TemperatureCelsius = 16.0, Condition = "Ясно", IconUrl = "icon1.png" },
                new() { Time = DateTime.Now.AddHours(2), TemperatureCelsius = 16.5, Condition = "Облачно", IconUrl = "icon2.png" }
            ],
            DailyForecast =
            [
                new() { Date = DateTime.Now.AddDays(1), DayOfWeek = "Пятница", MaxTemperatureCelsius = 18.0, Condition = "Ясно", IconUrl = "icon1.png" },
                new() { Date = DateTime.Now.AddDays(2), DayOfWeek = "Суббота", MaxTemperatureCelsius = 19.0, Condition = "Облачно", IconUrl = "icon2.png" }
            ]
        };

        var query = new GetWeatherQuery();
        var cancellationToken = CancellationToken.None;

        _mockWeatherService
            .Setup(x => x.GetWeatherDataAsync(cancellationToken))
            .ReturnsAsync(expectedWeatherData);

        // Act
        var result = await _handler.Handle(query, cancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedWeatherData);
        result.CurrentWeather.Should().NotBeNull();
        result.CurrentWeather!.TemperatureCelsius.Should().Be(15.5);
        result.HourlyForecast.Should().HaveCount(2);
        result.DailyForecast.Should().HaveCount(2);

        _mockWeatherService.Verify(x => x.GetWeatherDataAsync(cancellationToken), Times.Once);
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Fetching weather data")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldLogInformation_WhenCalled()
    {
        // Arrange
        var weatherData = new WeatherResponseDto
        {
            CurrentWeather = new CurrentWeatherDto
            {
                City = "Москва",
                TemperatureCelsius = 20.0,
                Condition = "Ясно",
                IconUrl = "https://example.com/icon.png",
                LastUpdated = DateTime.UtcNow
            }
        };

        var query = new GetWeatherQuery();
        var cancellationToken = CancellationToken.None;

        _mockWeatherService
            .Setup(x => x.GetWeatherDataAsync(cancellationToken))
            .ReturnsAsync(weatherData);

        // Act
        await _handler.Handle(query, cancellationToken);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Fetching weather data for Moscow")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Successfully fetched weather data")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldPropagateException_WhenServiceThrowsException()
    {
        // Arrange
        var expectedException = new Exception("API service unavailable");

        var query = new GetWeatherQuery();
        var cancellationToken = CancellationToken.None;

        _mockWeatherService
            .Setup(x => x.GetWeatherDataAsync(cancellationToken))
            .ThrowsAsync(expectedException);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(
            async () => await _handler.Handle(query, cancellationToken));

        // Assert
        exception.Message.Should().Be("API service unavailable");
        exception.Should().BeSameAs(expectedException);

        _mockWeatherService.Verify(x => x.GetWeatherDataAsync(cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldRespectCancellationToken_WhenCancelled()
    {
        // Arrange
        var cts = new CancellationTokenSource();
        var query = new GetWeatherQuery();

        _mockWeatherService
            .Setup(x => x.GetWeatherDataAsync(cts.Token))
            .ThrowsAsync(new OperationCanceledException("Operation was cancelled"));

        cts.Cancel();

        // Act
        var exception = await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await _handler.Handle(query, cts.Token));

        // Assert
        exception.Message.Should().Be("Operation was cancelled");
        _mockWeatherService.Verify(x => x.GetWeatherDataAsync(cts.Token), Times.Once);
    }
}
