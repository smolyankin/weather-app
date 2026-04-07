using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WeatherApp.Application.DTOs;
using WeatherApp.Application.Queries.GetWeather;
using WeatherApp.Api.Controllers;

namespace WeatherApp.UnitTests.Controllers;

public class WeatherControllerTests
{
    private readonly Mock<IMediator> _mockMediator;
    private readonly Mock<ILogger<WeatherController>> _mockLogger;
    private readonly WeatherController _controller;

    public WeatherControllerTests()
    {
        _mockMediator = new Mock<IMediator>();
        _mockLogger = new Mock<ILogger<WeatherController>>();
        _controller = new WeatherController(_mockMediator.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetWeather_ShouldReturnOkWithWeatherData_WhenMediatorReturnsValidData()
    {
        // Arrange
        var expectedWeatherData = new WeatherResponseDto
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
                new() { Time = DateTime.Now.AddHours(1), TemperatureCelsius = 23.0, Condition = "Ясно", IconUrl = "icon.png" }
            ],
            DailyForecast =
            [
                new() { Date = DateTime.Now.AddDays(1), DayOfWeek = "Пятница", MaxTemperatureCelsius = 25.0, Condition = "Ясно", IconUrl = "icon.png" }
            ]
        };

        _mockMediator
            .Setup(x => x.Send(It.IsAny<GetWeatherQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedWeatherData);

        var cancellationToken = CancellationToken.None;

        // Act
        var result = await _controller.GetWeather(cancellationToken);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
        okResult.Value.Should().BeEquivalentTo(expectedWeatherData);

        _mockMediator.Verify(x => x.Send(It.IsAny<GetWeatherQuery>(), cancellationToken), Times.Once);
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Weather API request received")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task GetWeather_ShouldReturnInternalServerError_WhenMediatorThrowsException()
    {
        // Arrange
        var expectedException = new Exception("Weather service unavailable");

        _mockMediator
            .Setup(x => x.Send(It.IsAny<GetWeatherQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        var cancellationToken = CancellationToken.None;

        // Act
        var result = await _controller.GetWeather(cancellationToken);

        // Assert
        var errorResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
        errorResult.StatusCode.Should().Be(500);

        var errorResponse = errorResult.Value.Should().BeAssignableTo<object>().Subject;
        errorResponse.Should().BeEquivalentTo(new { error = "Failed to retrieve weather data" });

        _mockMediator.Verify(x => x.Send(It.IsAny<GetWeatherQuery>(), cancellationToken), Times.Once);
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Error processing weather request")),
                expectedException,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task GetWeather_ShouldReturnInternalServerError_WhenOperationCancelled()
    {
        // Arrange
        var cts = new CancellationTokenSource();
        var expectedException = new OperationCanceledException("Request cancelled");

        _mockMediator
            .Setup(x => x.Send(It.IsAny<GetWeatherQuery>(), cts.Token))
            .ThrowsAsync(expectedException);

        cts.Cancel();

        // Act
        var result = await _controller.GetWeather(cts.Token);

        // Assert
        var errorResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
        errorResult.StatusCode.Should().Be(500);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                expectedException,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task GetWeather_ShouldLogInformation_WhenRequestStarts()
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

        _mockMediator
            .Setup(x => x.Send(It.IsAny<GetWeatherQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(weatherData);

        var cancellationToken = CancellationToken.None;

        // Act
        await _controller.GetWeather(cancellationToken);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Weather API request received")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task GetWeather_ShouldSendGetWeatherQuery_WithCorrectParameters()
    {
        // Arrange
        var weatherData = new WeatherResponseDto
        {
            CurrentWeather = new CurrentWeatherDto
            {
                City = "Москва",
                TemperatureCelsius = 15.0,
                Condition = "Облачно",
                IconUrl = "https://example.com/icon.png",
                LastUpdated = DateTime.UtcNow
            }
        };

        _mockMediator
            .Setup(x => x.Send(It.IsAny<GetWeatherQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(weatherData);

        var cancellationToken = CancellationToken.None;

        // Act
        await _controller.GetWeather(cancellationToken);

        // Assert
        _mockMediator.Verify(
            x => x.Send(
                It.Is<GetWeatherQuery>(q => q != null),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task GetWeather_ShouldHandleEmptyWeatherData_WhenServiceReturnsNullCurrentWeather()
    {
        // Arrange
        var emptyWeatherData = new WeatherResponseDto
        {
            CurrentWeather = null,
            HourlyForecast = [],
            DailyForecast = []
        };

        _mockMediator
            .Setup(x => x.Send(It.IsAny<GetWeatherQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyWeatherData);

        // Act
        var result = await _controller.GetWeather(CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
        okResult.Value.Should().BeEquivalentTo(emptyWeatherData);
    }

    [Fact]
    public async Task GetWeather_ShouldPassCancellationToken_ToMediator()
    {
        // Arrange
        var cts = new CancellationTokenSource();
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

        _mockMediator
            .Setup(x => x.Send(It.IsAny<GetWeatherQuery>(), cts.Token))
            .ReturnsAsync(weatherData);

        // Act
        await _controller.GetWeather(cts.Token);

        // Assert
        _mockMediator.Verify(
            x => x.Send(
                It.IsAny<GetWeatherQuery>(),
                cts.Token),
            Times.Once);
    }
}
