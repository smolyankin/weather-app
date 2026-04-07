using System.Globalization;
using WeatherApp.Application.DTOs;

namespace WeatherApp.Infrastructure.Services;

public static class WeatherApiMappingProfile
{
    public static WeatherResponseDto MapToDto(WeatherApiResponse apiResponse)
    {
        var current = apiResponse.Current;
        var location = apiResponse.Location;
        var localNow = DateTime.Parse(location.Localtime);

        return new WeatherResponseDto
        {
            CurrentWeather = new CurrentWeatherDto
            {
                City = location.Name,
                TemperatureCelsius = current.TempC,
                Condition = current.Condition.Text,
                IconUrl = $"https:{current.Condition.Icon}",
                LastUpdated = localNow
            },
            HourlyForecast = GetFilteredHourlyForecast(apiResponse.Forecast.Forecastday, localNow),
            DailyForecast = [.. apiResponse.Forecast.Forecastday
                .Select(day => new DailyForecastDto
                {
                    Date = DateTime.Parse(day.Date),
                    DayOfWeek = CultureInfo.GetCultureInfo("ru-RU")
                        .DateTimeFormat
                        .GetDayName(DateTime.Parse(day.Date).DayOfWeek),
                    MaxTemperatureCelsius = day.Day.MaxtempC,
                    Condition = day.Day.Condition.Text,
                    IconUrl = $"https:{day.Day.Condition.Icon}"
                })]
        };
    }

    private static List<HourlyForecastDto> GetFilteredHourlyForecast(List<Forecastday> forecastDays, DateTime localNow)
    {
        var result = new List<HourlyForecastDto>();

        var today = forecastDays.FirstOrDefault();
        if (today != null)
        {
            var remainingHoursToday = today.Hour
                .Where(hour => DateTime.Parse(hour.Time) >= localNow)
                .Select(hour => new HourlyForecastDto
                {
                    Time = DateTime.Parse(hour.Time),
                    TemperatureCelsius = hour.TempC,
                    Condition = hour.Condition.Text,
                    IconUrl = $"https:{hour.Condition.Icon}"
                });
            result.AddRange(remainingHoursToday);
        }

        if (forecastDays.Count > 1)
        {
            var tomorrow = forecastDays[1];
            var allHoursTomorrow = tomorrow.Hour
                .Select(hour => new HourlyForecastDto
                {
                    Time = DateTime.Parse(hour.Time),
                    TemperatureCelsius = hour.TempC,
                    Condition = hour.Condition.Text,
                    IconUrl = $"https:{hour.Condition.Icon}"
                });
            result.AddRange(allHoursTomorrow);
        }

        return result;
    }
}
