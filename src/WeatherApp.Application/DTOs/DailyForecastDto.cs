namespace WeatherApp.Application.DTOs;

/// <summary>
/// Дневной прогноз.
/// </summary>
public class DailyForecastDto
{
    /// <summary>
    /// Дата.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// День недели.
    /// </summary>
    public string DayOfWeek { get; set; } = string.Empty;

    /// <summary>
    /// Максимальная температура в Цельсиях.
    /// </summary>
    public double? MaxTemperatureCelsius { get; set; }

    /// <summary>
    /// Описание погоды.
    /// </summary>
    public string? Condition { get; set; }

    /// <summary>
    /// URL иконки.
    /// </summary>
    public string? IconUrl { get; set; }
}
