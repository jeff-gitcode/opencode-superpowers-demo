namespace WeatherApi.Services;

using System.Text.Json;
using WeatherApi.Models;

public class OpenMeteoWeatherService : IWeatherService
{
    private readonly IHttpClientFactory _httpClientFactory;

    private static readonly Dictionary<string, (double Lat, double Lon)> _cities =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["London"]   = (51.5074, -0.1278),
            ["Paris"]    = (48.8566,  2.3522),
            ["Tokyo"]    = (35.6762, 139.6503),
            ["New York"] = (40.7128, -74.0060),
            ["Sydney"]   = (-33.8688, 151.2093),
        };

    public OpenMeteoWeatherService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private (string CityName, double Lat, double Lon)? Resolve(string? city, double? lat, double? lon)
    {
        if (city is not null)
        {
            if (!_cities.TryGetValue(city, out var coords))
                return null;
            return (city, coords.Lat, coords.Lon);
        }

        if (lat is not null && lon is not null)
        {
            var cityName = $"{lat.Value:F4},{lon.Value:F4}";
            return (cityName, lat.Value, lon.Value);
        }

        return null;
    }

    private static string WmoCondition(int code) => code switch
    {
        0 => "Clear Sky",
        1 or 2 or 3 => "Partly Cloudy",
        45 or 48 => "Foggy",
        51 or 53 or 55 => "Drizzle",
        61 or 63 or 65 => "Rain",
        71 or 73 or 75 => "Snow",
        80 or 81 or 82 => "Rain Showers",
        95 => "Thunderstorm",
        _ => "Unknown"
    };

    public async Task<CurrentWeatherResponse?> GetCurrentAsync(string? city, double? lat, double? lon)
    {
        var resolved = Resolve(city, lat, lon);
        if (resolved is null)
            return null;

        var (cityName, resolvedLat, resolvedLon) = resolved.Value;

        var url = $"https://api.open-meteo.com/v1/forecast?latitude={resolvedLat}&longitude={resolvedLon}" +
                  "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weathercode&timezone=UTC";

        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var current = doc.RootElement.GetProperty("current");

        var temperature = current.GetProperty("temperature_2m").GetDouble();
        var feelsLike = current.GetProperty("apparent_temperature").GetDouble();
        var humidity = current.GetProperty("relative_humidity_2m").GetInt32();
        var windSpeed = current.GetProperty("wind_speed_10m").GetDouble();
        var weatherCode = current.GetProperty("weathercode").GetInt32();

        return new CurrentWeatherResponse
        {
            City         = cityName,
            Latitude     = resolvedLat,
            Longitude    = resolvedLon,
            Temperature  = temperature,
            FeelsLike    = feelsLike,
            Condition    = WmoCondition(weatherCode),
            Humidity     = humidity,
            WindSpeedKph = windSpeed,
            RetrievedAt  = DateTimeOffset.UtcNow,
        };
    }

    public async Task<WeatherForecastResponse?> GetForecastAsync(string? city, double? lat, double? lon, int days)
    {
        var resolved = Resolve(city, lat, lon);
        if (resolved is null)
            return null;

        var (cityName, resolvedLat, resolvedLon) = resolved.Value;

        var url = $"https://api.open-meteo.com/v1/forecast?latitude={resolvedLat}&longitude={resolvedLon}" +
                  $"&daily=weathercode,temperature_2m_max,temperature_2m_min,precipitation_sum,wind_speed_10m_max&timezone=UTC&forecast_days={days}";

        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var daily = doc.RootElement.GetProperty("daily");

        var dates = daily.GetProperty("time").EnumerateArray().ToList();
        var codes = daily.GetProperty("weathercode").EnumerateArray().ToList();
        var maxTemps = daily.GetProperty("temperature_2m_max").EnumerateArray().ToList();
        var minTemps = daily.GetProperty("temperature_2m_min").EnumerateArray().ToList();
        var precips = daily.GetProperty("precipitation_sum").EnumerateArray().ToList();
        var winds = daily.GetProperty("wind_speed_10m_max").EnumerateArray().ToList();

        var forecastDays = Enumerable.Range(0, dates.Count).Select(i => new ForecastDayResponse
        {
            Date            = DateOnly.Parse(dates[i].GetString()!),
            Condition       = WmoCondition(codes[i].GetInt32()),
            HighTempC       = maxTemps[i].ValueKind == JsonValueKind.Null ? 0 : maxTemps[i].GetDouble(),
            LowTempC        = minTemps[i].ValueKind == JsonValueKind.Null ? 0 : minTemps[i].GetDouble(),
            PrecipitationMm = precips[i].ValueKind == JsonValueKind.Null ? 0 : precips[i].GetDouble(),
            WindSpeedKph    = winds[i].ValueKind == JsonValueKind.Null ? 0 : winds[i].GetDouble(),
        }).ToList();

        return new WeatherForecastResponse
        {
            City      = cityName,
            Latitude  = resolvedLat,
            Longitude = resolvedLon,
            Days      = forecastDays,
        };
    }
}
