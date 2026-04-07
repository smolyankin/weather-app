namespace WeatherApp.Application.DTOs;

/// <summary>
/// Погода.
/// </summary>
public class WeatherResponseDto
{
    /// <summary>
    /// Текущая.
    /// </summary>
    public CurrentWeatherDto? CurrentWeather { get; set; }

    /// <summary>
    /// Часовая.
    /// </summary>
    public List<HourlyForecastDto> HourlyForecast { get; set; } = new();

    /// <summary>
    /// Дневная.
    /// </summary>
    public List<DailyForecastDto> DailyForecast { get; set; } = new();
}
