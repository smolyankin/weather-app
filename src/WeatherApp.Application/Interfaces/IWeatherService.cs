using WeatherApp.Application.DTOs;

namespace WeatherApp.Application.Interfaces;

public interface IWeatherService
{
    Task<WeatherResponseDto> GetWeatherDataAsync(CancellationToken cancellationToken = default);
}
