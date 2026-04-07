namespace WeatherApp.Application.DTOs;

/// <summary>
/// Часовой прогноз.
/// </summary>
public class HourlyForecastDto
{
    /// <summary>
    /// Дата.
    /// </summary>
    public DateTime Time { get; set; }

    /// <summary>
    /// Температура в Цельсиях.
    /// </summary>
    public double? TemperatureCelsius { get; set; }

    /// <summary>
    /// Описание погоды.
    /// </summary>
    public string? Condition { get; set; }

    /// <summary>
    /// URL иконки.
    /// </summary>
    public string? IconUrl { get; set; }
}
