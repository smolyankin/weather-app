using MediatR;
using Microsoft.AspNetCore.Mvc;
using WeatherApp.Application.DTOs;
using WeatherApp.Application.Queries.GetWeather;

namespace WeatherApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<WeatherController> _logger;

    public WeatherController(IMediator mediator, ILogger<WeatherController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Получить погоду.
    /// </summary>
    /// <param name="cancellationToken">Токен.</param>
    /// <returns>Текущая, почасовая и дневная погода.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(WeatherResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<WeatherResponseDto>> GetWeather(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Weather API request received");

            var weatherData = await _mediator.Send(new GetWeatherQuery(), cancellationToken);

            return Ok(weatherData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing weather request");
            return StatusCode(500, new { error = "Failed to retrieve weather data" });
        }
    }
}
