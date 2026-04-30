namespace WeatherApi.Models;

public class CurrentWeatherResponse
{
    public string City { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public string Condition { get; set; } = string.Empty;
    public int Humidity { get; set; }
    public double WindSpeedKph { get; set; }
    public DateTimeOffset RetrievedAt { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
