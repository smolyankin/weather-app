using MediatR;
using Microsoft.Extensions.Logging;
using WeatherApp.Application.DTOs;
using WeatherApp.Application.Interfaces;

namespace WeatherApp.Application.Queries.GetWeather;

public class GetWeatherQueryHandler : IRequestHandler<GetWeatherQuery, WeatherResponseDto>
{
    private readonly IWeatherService _weatherService;
    private readonly ILogger<GetWeatherQueryHandler> _logger;

    public GetWeatherQueryHandler(
        IWeatherService weatherService,
        ILogger<GetWeatherQueryHandler> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    public async Task<WeatherResponseDto> Handle(
        GetWeatherQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching weather data for Moscow");

        var weatherData = await _weatherService.GetWeatherDataAsync(cancellationToken);

        _logger.LogInformation("Successfully fetched weather data");

        return weatherData;
    }
}
