using WeatherApi.Models;
using WeatherApi.Data;
using Microsoft.EntityFrameworkCore;

namespace WeatherApi.Services;

public interface ICityService
{
    Task<List<City>> GetAllCitiesAsync();
    Task<City?> GetCityByIdAsync(int id);
    Task<City?> GetCityByNameAsync(string name);
    Task<City> CreateCityAsync(string name, string country, double latitude, double longitude);
    Task<City> UpdateCityAsync(int id, string name, string country, double latitude, double longitude);
    Task DeleteCityAsync(int id);
}

public class CityService : ICityService
{
    private readonly WeatherDbContext _context;

    public CityService(WeatherDbContext context)
    {
        _context = context;
    }

    public async Task<List<City>> GetAllCitiesAsync()
    {
        return await _context.Cities
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<City?> GetCityByIdAsync(int id)
    {
        return await _context.Cities
            .Include(c => c.Forecasts)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<City?> GetCityByNameAsync(string name)
    {
        return await _context.Cities
            .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
    }

    public async Task<City> CreateCityAsync(string name, string country, double latitude, double longitude)
    {
        var city = new City
        {
            Name = name,
            Country = country,
            Latitude = latitude,
            Longitude = longitude
        };

        _context.Cities.Add(city);
        await _context.SaveChangesAsync();
        return city;
    }

    public async Task<City> UpdateCityAsync(int id, string name, string country, double latitude, double longitude)
    {
        var city = await _context.Cities.FindAsync(id);
        if (city == null)
            throw new KeyNotFoundException($"City with id {id} not found");

        city.Name = name;
        city.Country = country;
        city.Latitude = latitude;
        city.Longitude = longitude;
        city.UpdatedAt = DateTime.UtcNow;

        _context.Cities.Update(city);
        await _context.SaveChangesAsync();
        return city;
    }

    public async Task DeleteCityAsync(int id)
    {
        var city = await _context.Cities.FindAsync(id);
        if (city == null)
            throw new KeyNotFoundException($"City with id {id} not found");

        _context.Cities.Remove(city);
        await _context.SaveChangesAsync();
    }
}
