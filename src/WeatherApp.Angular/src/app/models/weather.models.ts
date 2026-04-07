export interface CurrentWeatherDto {
  city: string;
  temperatureCelsius: number | null;
  condition: string | null;
  iconUrl: string | null;
  lastUpdated: Date | null;
}

export interface HourlyForecastDto {
  time: Date;
  temperatureCelsius: number | null;
  condition: string | null;
  iconUrl: string | null;
}

export interface DailyForecastDto {
  date: Date;
  dayOfWeek: string;
  maxTemperatureCelsius: number | null;
  condition: string | null;
  iconUrl: string | null;
}

export interface WeatherResponseDto {
  currentWeather: CurrentWeatherDto | null;
  hourlyForecast: HourlyForecastDto[];
  dailyForecast: DailyForecastDto[];
}

export interface ApiError {
  error: string;
}
