namespace WeatherApi.Models;

public class WeatherForecastResponse
{
    public string City { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public List<ForecastDayResponse> Days { get; set; } = new();
}
