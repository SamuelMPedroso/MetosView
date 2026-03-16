using WeatherApi.Models;
using WeatherApi.Data;
using Microsoft.EntityFrameworkCore;

namespace WeatherApi.Services;

public interface IWeatherService
{
    Task<WeatherForecast?> GetLatestWeatherByCityIdAsync(int cityId);
    Task<List<WeatherForecast>> GetWeatherHistoryByCityIdAsync(int cityId, int days = 7);
    Task RefreshWeatherDataAsync(int cityId);
    Task SaveWeatherForecastAsync(int cityId, WeatherData weatherData);
}

public class WeatherService : IWeatherService
{
    private readonly WeatherDbContext _context;
    private readonly IWeatherApiClient _weatherApiClient;

    public WeatherService(WeatherDbContext context, IWeatherApiClient weatherApiClient)
    {
        _context = context;
        _weatherApiClient = weatherApiClient;
    }

    public async Task<WeatherForecast?> GetLatestWeatherByCityIdAsync(int cityId)
    {
        return await _context.WeatherForecasts
            .Where(w => w.CityId == cityId)
            .OrderByDescending(w => w.Date)
            .FirstOrDefaultAsync();
    }

    public async Task<List<WeatherForecast>> GetWeatherHistoryByCityIdAsync(int cityId, int days = 7)
    {
        var startDate = DateTime.UtcNow.AddDays(-days);
        return await _context.WeatherForecasts
            .Where(w => w.CityId == cityId && w.Date >= startDate)
            .OrderByDescending(w => w.Date)
            .ToListAsync();
    }

    public async Task RefreshWeatherDataAsync(int cityId)
    {
        var city = await _context.Cities.FindAsync(cityId);
        if (city == null)
            throw new KeyNotFoundException($"City with id {cityId} not found");

        var weatherData = await _weatherApiClient.GetCurrentWeatherAsync(city.Latitude, city.Longitude);
        if (weatherData != null)
        {
            await SaveWeatherForecastAsync(cityId, weatherData);
        }
    }

    public async Task SaveWeatherForecastAsync(int cityId, WeatherData weatherData)
    {
        var forecast = new WeatherForecast
        {
            CityId = cityId,
            Date = DateTime.UtcNow,
            Temperature = weatherData.Temperature,
            FeelsLike = weatherData.FeelsLike,
            Humidity = weatherData.Humidity,
            Pressure = weatherData.Pressure,
            WindSpeed = weatherData.WindSpeed,
            CloudPercentage = weatherData.CloudPercentage,
            Precipitation = weatherData.Precipitation,
            Description = weatherData.Description,
            WeatherMain = weatherData.WeatherMain,
            IconUrl = weatherData.IconUrl
        };

        _context.WeatherForecasts.Add(forecast);
        await _context.SaveChangesAsync();
    }
}
