namespace WeatherApi.Services;

using WeatherApi.Models;

public class MockWeatherService : IWeatherService
{
    private static readonly Random _rng = new();

    private static readonly Dictionary<string, (double Lat, double Lon)> _cities =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["London"]   = (51.5074, -0.1278),
            ["Paris"]    = (48.8566,  2.3522),
            ["Tokyo"]    = (35.6762, 139.6503),
            ["New York"] = (40.7128, -74.0060),
            ["Sydney"]   = (-33.8688, 151.2093),
        };

    private static readonly string[] _conditions =
        ["Sunny", "Partly Cloudy", "Cloudy", "Rainy", "Stormy", "Windy", "Foggy", "Snowy"];

    private double RandBetween(double min, double max) =>
        min + _rng.NextDouble() * (max - min);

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
            // Find the nearest known city
            var nearest = _cities
                .OrderBy(kv => Distance(kv.Value.Lat, kv.Value.Lon, lat.Value, lon.Value))
                .First();
            return (nearest.Key, lat.Value, lon.Value);
        }

        return null;
    }

    private static double Distance(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = lat1 - lat2;
        var dLon = lon1 - lon2;
        return Math.Sqrt(dLat * dLat + dLon * dLon);
    }

    public Task<CurrentWeatherResponse?> GetCurrentAsync(string? city, double? lat, double? lon)
    {
        var resolved = Resolve(city, lat, lon);
        if (resolved is null)
            return Task.FromResult<CurrentWeatherResponse?>(null);

        var (cityName, resolvedLat, resolvedLon) = resolved.Value;
        var temp = Math.Round(RandBetween(-5, 35), 1);

        var result = new CurrentWeatherResponse
        {
            City         = cityName,
            Latitude     = resolvedLat,
            Longitude    = resolvedLon,
            Temperature  = temp,
            FeelsLike    = Math.Round(temp + RandBetween(-3, 3), 1),
            Condition    = _conditions[_rng.Next(_conditions.Length)],
            Humidity     = _rng.Next(30, 91),
            WindSpeedKph = Math.Round(RandBetween(5, 50), 1),
            RetrievedAt  = DateTimeOffset.UtcNow,
        };

        return Task.FromResult<CurrentWeatherResponse?>(result);
    }

    public Task<WeatherForecastResponse?> GetForecastAsync(string? city, double? lat, double? lon, int days)
    {
        var resolved = Resolve(city, lat, lon);
        if (resolved is null)
            return Task.FromResult<WeatherForecastResponse?>(null);

        var (cityName, resolvedLat, resolvedLon) = resolved.Value;

        var forecastDays = Enumerable.Range(1, days).Select(offset =>
        {
            var high = Math.Round(RandBetween(-5, 35), 1);
            return new ForecastDayResponse
            {
                Date             = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(offset)),
                Condition        = _conditions[_rng.Next(_conditions.Length)],
                HighTempC        = high,
                LowTempC         = Math.Round(high - RandBetween(3, 10), 1),
                PrecipitationMm  = Math.Round(RandBetween(0, 20), 1),
                WindSpeedKph     = Math.Round(RandBetween(5, 50), 1),
            };
        }).ToList();

        var result = new WeatherForecastResponse
        {
            City      = cityName,
            Latitude  = resolvedLat,
            Longitude = resolvedLon,
            Days      = forecastDays,
        };

        return Task.FromResult<WeatherForecastResponse?>(result);
    }
}
