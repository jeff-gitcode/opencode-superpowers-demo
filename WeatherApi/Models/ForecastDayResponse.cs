namespace WeatherApi.Models;

public class ForecastDayResponse
{
    public DateOnly Date { get; set; }
    public string Condition { get; set; } = string.Empty;
    public double HighTempC { get; set; }
    public double LowTempC { get; set; }
    public double PrecipitationMm { get; set; }
    public double WindSpeedKph { get; set; }
}
