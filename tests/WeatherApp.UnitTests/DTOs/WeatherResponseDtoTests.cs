using FluentAssertions;
using WeatherApp.Application.DTOs;

namespace WeatherApp.UnitTests.DTOs;

public class WeatherResponseDtoTests
{
    [Fact]
    public void WeatherResponseDto_ShouldInitializeWithEmptyCollections_WhenCreated()
    {
        // Arrange
        var response = new WeatherResponseDto();

        // Act
        var hourlyForecast = response.HourlyForecast;
        var dailyForecast = response.DailyForecast;
        var currentWeather = response.CurrentWeather;

        // Assert
        hourlyForecast.Should().NotBeNull();
        hourlyForecast.Should().BeEmpty();
        dailyForecast.Should().NotBeNull();
        dailyForecast.Should().BeEmpty();
        currentWeather.Should().BeNull();
    }

    [Fact]
    public void WeatherResponseDto_ShouldAllowSettingCurrentWeather_WhenHasData()
    {
        // Arrange
        var response = new WeatherResponseDto();
        var expectedCurrentWeather = new CurrentWeatherDto
        {
            City = "Москва",
            TemperatureCelsius = 20.5,
            Condition = "Солнечно",
            IconUrl = "https://example.com/icon.png",
            LastUpdated = DateTime.UtcNow
        };

        // Act
        response.CurrentWeather = expectedCurrentWeather;

        // Assert
        response.CurrentWeather.Should().BeEquivalentTo(expectedCurrentWeather);
        response.CurrentWeather!.TemperatureCelsius.Should().Be(20.5);
        response.CurrentWeather.Condition.Should().Be("Солнечно");
    }

    [Fact]
    public void WeatherResponseDto_ShouldAllowMultipleHourlyForecasts_WhenAdded()
    {
        // Arrange
        var response = new WeatherResponseDto();
        var forecasts = new List<HourlyForecastDto>
        {
            new() { Time = DateTime.Now.AddHours(1), TemperatureCelsius = 15.0, Condition = "Ясно", IconUrl = "icon1.png" },
            new() { Time = DateTime.Now.AddHours(2), TemperatureCelsius = 16.0, Condition = "Облачно", IconUrl = "icon2.png" },
            new() { Time = DateTime.Now.AddHours(3), TemperatureCelsius = 17.0, Condition = "Дождь", IconUrl = "icon3.png" }
        };

        // Act
        response.HourlyForecast = forecasts;

        // Assert
        response.HourlyForecast.Should().HaveCount(3);
        response.HourlyForecast[0].TemperatureCelsius.Should().Be(15.0);
        response.HourlyForecast[1].TemperatureCelsius.Should().Be(16.0);
        response.HourlyForecast[2].TemperatureCelsius.Should().Be(17.0);
    }

    [Fact]
    public void WeatherResponseDto_ShouldAllowMultipleDailyForecasts_WhenAdded()
    {
        // Arrange
        var response = new WeatherResponseDto();
        var forecasts = new List<DailyForecastDto>
        {
            new() { Date = DateTime.Now.AddDays(1), DayOfWeek = "Пятница", MaxTemperatureCelsius = 20.0, Condition = "Ясно", IconUrl = "icon1.png" },
            new() { Date = DateTime.Now.AddDays(2), DayOfWeek = "Суббота", MaxTemperatureCelsius = 21.0, Condition = "Облачно", IconUrl = "icon2.png" }
        };

        // Act
        response.DailyForecast = forecasts;

        // Assert
        response.DailyForecast.Should().HaveCount(2);
        response.DailyForecast[0].MaxTemperatureCelsius.Should().Be(20.0);
        response.DailyForecast[1].MaxTemperatureCelsius.Should().Be(21.0);
    }

    [Fact]
    public void CurrentWeatherDto_ShouldAllowSettingAllProperties_WhenCreated()
    {
        // Arrange
        var currentWeather = new CurrentWeatherDto
        {
            City = "Москва",
            TemperatureCelsius = 18.5,
            Condition = "Облачно с прояснениями",
            IconUrl = "https://example.com/icon.png",
            LastUpdated = DateTime.UtcNow
        };

        // Act
        var temperature = currentWeather.TemperatureCelsius;
        var condition = currentWeather.Condition;
        var city = currentWeather.City;
        var iconUrl = currentWeather.IconUrl;
        var lastUpdated = currentWeather.LastUpdated;

        // Assert
        temperature.Should().Be(18.5);
        condition.Should().Be("Облачно с прояснениями");
        city.Should().Be("Москва");
        iconUrl.Should().Be("https://example.com/icon.png");
        lastUpdated.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void HourlyForecastDto_ShouldAllowSettingDateTime_WhenCreated()
    {
        // Arrange
        var expectedDateTime = new DateTime(2026, 4, 2, 15, 30, 0, DateTimeKind.Utc);
        var forecast = new HourlyForecastDto
        {
            Time = expectedDateTime,
            TemperatureCelsius = 14.0,
            Condition = "Ясно",
            IconUrl = "icon.png"
        };

        // Act
        var actualDateTime = forecast.Time;

        // Assert
        actualDateTime.Should().Be(expectedDateTime);
        actualDateTime.Kind.Should().Be(expectedDateTime.Kind);
    }

    [Fact]
    public void DailyForecastDto_ShouldAllowSettingDate_WhenCreated()
    {
        // Arrange
        var expectedDate = new DateTime(2026, 4, 3);
        var forecast = new DailyForecastDto
        {
            Date = expectedDate,
            DayOfWeek = "Пятница",
            MaxTemperatureCelsius = 22.0,
            Condition = "Ясно",
            IconUrl = "icon.png"
        };

        // Act
        var actualDate = forecast.Date;

        // Assert
        actualDate.Should().Be(expectedDate);
        actualDate.Year.Should().Be(2026);
        actualDate.Month.Should().Be(4);
        actualDate.Day.Should().Be(3);
    }

    [Fact]
    public void DailyForecastDto_ShouldHandleDayOfWeek_WhenSet()
    {
        // Arrange
        var forecast = new DailyForecastDto
        {
            Date = DateTime.Now.AddDays(1),
            DayOfWeek = "Суббота",
            MaxTemperatureCelsius = 25.0,
            Condition = "Ясно",
            IconUrl = "icon.png"
        };

        // Act
        var dayOfWeek = forecast.DayOfWeek;
        var maxTemp = forecast.MaxTemperatureCelsius;

        // Assert
        dayOfWeek.Should().Be("Суббота");
        maxTemp.Should().Be(25.0);
    }

    [Fact]
    public void CurrentWeatherDto_ShouldHaveDefaultCity_WhenNotSet()
    {
        // Arrange
        var currentWeather = new CurrentWeatherDto();

        // Act
        var city = currentWeather.City;

        // Assert
        city.Should().Be("Moscow");
    }

    [Fact]
    public void HourlyForecastDto_ShouldHandleNullableTemperature_WhenNotSet()
    {
        // Arrange
        var forecast = new HourlyForecastDto
        {
            Time = DateTime.Now,
            Condition = "Неизвестно"
        };

        // Act
        var temperature = forecast.TemperatureCelsius;

        // Assert
        temperature.Should().BeNull();
    }
}
