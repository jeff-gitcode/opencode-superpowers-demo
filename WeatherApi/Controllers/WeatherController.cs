using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("weather")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    /// <summary>
    /// Get current weather conditions for a location.
    /// </summary>
    /// <param name="city">City name (e.g. London)</param>
    /// <param name="lat">Latitude (requires lon)</param>
    /// <param name="lon">Longitude (requires lat)</param>
    [HttpGet("current")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CurrentWeatherResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> GetCurrent(
        [FromQuery] string? city,
        [FromQuery] double? lat,
        [FromQuery] double? lon)
    {
        if (lat.HasValue != lon.HasValue)
            return BadRequest(new ErrorResponse { Message = "Both lat and lon are required together." });

        if (string.IsNullOrEmpty(city) && !(lat.HasValue && lon.HasValue))
            return BadRequest(new ErrorResponse { Message = "Provide either city or both lat and lon." });

        var result = await _weatherService.GetCurrentAsync(city, lat, lon);
        if (result is null)
            return NotFound(new ErrorResponse { Message = "Location not found." });

        return Ok(result);
    }

    /// <summary>
    /// Get a multi-day weather forecast for a location.
    /// </summary>
    /// <param name="city">City name (e.g. London)</param>
    /// <param name="lat">Latitude (requires lon)</param>
    /// <param name="lon">Longitude (requires lat)</param>
    /// <param name="days">Number of forecast days (1–14, default 7)</param>
    [HttpGet("forecast")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(WeatherForecastResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> GetForecast(
        [FromQuery] string? city,
        [FromQuery] double? lat,
        [FromQuery] double? lon,
        [FromQuery] int days = 7)
    {
        if (days < 1 || days > 14)
            return BadRequest(new ErrorResponse { Message = "days must be between 1 and 14." });

        if (lat.HasValue != lon.HasValue)
            return BadRequest(new ErrorResponse { Message = "Both lat and lon are required together." });

        if (string.IsNullOrEmpty(city) && !(lat.HasValue && lon.HasValue))
            return BadRequest(new ErrorResponse { Message = "Provide either city or both lat and lon." });

        var result = await _weatherService.GetForecastAsync(city, lat, lon, days);
        if (result is null)
            return NotFound(new ErrorResponse { Message = "Location not found." });

        return Ok(result);
    }
}
