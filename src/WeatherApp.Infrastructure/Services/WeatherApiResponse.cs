using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Services;

public class WeatherApiResponse
{
    [JsonPropertyName("location")]
    public Location Location { get; set; } = new();
    [JsonPropertyName("current")]
    public Current Current { get; set; } = new();
    [JsonPropertyName("forecast")]
    public Forecast Forecast { get; set; } = new();
}

public class Location
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("region")]
    public string Region { get; set; } = string.Empty;
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;
    [JsonPropertyName("lat")]
    public double Lat { get; set; }
    [JsonPropertyName("lon")]
    public double Lon { get; set; }
    [JsonPropertyName("tz_id")]
    public string TzId { get; set; } = string.Empty;
    [JsonPropertyName("localtime_epoch")]
    public long LocaltimeEpoch { get; set; }
    [JsonPropertyName("localtime")]
    public string Localtime { get; set; } = string.Empty;
}

public class Current
{
    [JsonPropertyName("temp_c")]
    public double TempC { get; set; }
    [JsonPropertyName("temp_f")]
    public double TempF { get; set; }
    [JsonPropertyName("condition")]
    public Condition Condition { get; set; } = new();
    [JsonPropertyName("wind_mph")]
    public double WindMph { get; set; }
    [JsonPropertyName("wind_kph")]
    public double WindKph { get; set; }
    [JsonPropertyName("wind_degree")]
    public int WindDegree { get; set; }
    [JsonPropertyName("wind_dir")]
    public string WindDir { get; set; } = string.Empty;
    [JsonPropertyName("pressure_mb")]
    public double PressureMb { get; set; }
    [JsonPropertyName("precip_mm")]
    public double PrecipMm { get; set; }
    [JsonPropertyName("humidity")]
    public int Humidity { get; set; }
    [JsonPropertyName("cloud")]
    public int Cloud { get; set; }
    [JsonPropertyName("feelslike_c")]
    public double FeelslikeC { get; set; }
    [JsonPropertyName("vis_km")]
    public double VisKm { get; set; }
    [JsonPropertyName("uv")]
    public double Uv { get; set; }
}

public class Condition
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
    [JsonPropertyName("code")]
    public int Code { get; set; }
}

public class Forecast
{
    [JsonPropertyName("forecastday")]
    public List<Forecastday> Forecastday { get; set; } = new();
}

public class Forecastday
{
    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;
    [JsonPropertyName("day")]
    public Day Day { get; set; } = new();
    [JsonPropertyName("astro")]
    public Astro Astro { get; set; } = new();
    [JsonPropertyName("hour")]
    public List<Hour> Hour { get; set; } = new();
}

public class Day
{
    [JsonPropertyName("maxtemp_c")]
    public double MaxtempC { get; set; }
    [JsonPropertyName("mintemp_c")]
    public double MintempC { get; set; }
    [JsonPropertyName("avgtemp_c")]
    public double AvgtempC { get; set; }
    [JsonPropertyName("maxwind_kph")]
    public double MaxwindKph { get; set; }
    [JsonPropertyName("totalprecip_mm")]
    public double TotalprecipMm { get; set; }
    [JsonPropertyName("avgvis_km")]
    public double AvgvisKm { get; set; }
    [JsonPropertyName("avghumidity")]
    public double Avghumidity { get; set; }
    [JsonPropertyName("daily_will_it_rain")]
    public int DailyWillItRain { get; set; }
    [JsonPropertyName("daily_chance_of_rain")]
    public int DailyChanceOfRain { get; set; }
    [JsonPropertyName("condition")]
    public Condition Condition { get; set; } = new();
    [JsonPropertyName("uv")]
    public double Uv { get; set; }
}

public class Astro
{
    [JsonPropertyName("sunrise")]
    public string Sunrise { get; set; } = string.Empty;
    [JsonPropertyName("sunset")]
    public string Sunset { get; set; } = string.Empty;
}

public class Hour
{
    [JsonPropertyName("time_epoch")]
    public long TimeEpoch { get; set; }
    [JsonPropertyName("time")]
    public string Time { get; set; } = string.Empty;
    [JsonPropertyName("temp_c")]
    public double TempC { get; set; }
    [JsonPropertyName("temp_f")]
    public double TempF { get; set; }
    [JsonPropertyName("is_day")]
    public int IsDay { get; set; }
    [JsonPropertyName("condition")]
    public Condition Condition { get; set; } = new();
    [JsonPropertyName("wind_kph")]
    public double WindKph { get; set; }
    [JsonPropertyName("wind_degree")]
    public int WindDegree { get; set; }
    [JsonPropertyName("wind_dir")]
    public string WindDir { get; set; } = string.Empty;
    [JsonPropertyName("pressure_mb")]
    public double PressureMb { get; set; }
    [JsonPropertyName("precip_mm")]
    public double PrecipMm { get; set; }
    [JsonPropertyName("humidity")]
    public int Humidity { get; set; }
    [JsonPropertyName("cloud")]
    public int Cloud { get; set; }
    [JsonPropertyName("feelslike_c")]
    public double FeelslikeC { get; set; }
    [JsonPropertyName("vis_km")]
    public double VisKm { get; set; }
    [JsonPropertyName("chance_of_rain")]
    public int ChanceOfRain { get; set; }
    [JsonPropertyName("gust_kph")]
    public double GustKph { get; set; }
}
