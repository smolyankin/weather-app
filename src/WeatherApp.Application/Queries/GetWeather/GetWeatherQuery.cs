using MediatR;
using WeatherApp.Application.DTOs;

namespace WeatherApp.Application.Queries.GetWeather;

public record GetWeatherQuery : IRequest<WeatherResponseDto>;