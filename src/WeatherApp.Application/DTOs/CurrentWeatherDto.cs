namespace WeatherApp.Application.DTOs;

/// <summary>
/// Текущая погода.
/// </summary>
public class CurrentWeatherDto
{
    /// <summary>
    /// Город.
    /// </summary>
    public string City { get; set; } = "Moscow";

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

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime? LastUpdated { get; set; }
}
