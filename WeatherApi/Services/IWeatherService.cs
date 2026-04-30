namespace WeatherApi.Services;

using WeatherApi.Models;

public interface IWeatherService
{
    Task<CurrentWeatherResponse?> GetCurrentAsync(string? city, double? lat, double? lon);
    Task<WeatherForecastResponse?> GetForecastAsync(string? city, double? lat, double? lon, int days);
}
