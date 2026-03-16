using WeatherApi.Data;
using WeatherApi.Models;
using Microsoft.EntityFrameworkCore;

namespace WeatherApi.Seeders;

public static class DataSeeder
{
    public static async Task SeedAsync(WeatherDbContext context)
    {
        if (await context.Cities.AnyAsync())
            return;

        var cities = new List<City>
        {
            new City
            {
                Name = "São Paulo",
                Country = "Brasil",
                Latitude = -23.5505,
                Longitude = -46.6333
            },
            new City
            {
                Name = "Rio de Janeiro",
                Country = "Brasil",
                Latitude = -22.9068,
                Longitude = -43.1729
            },
            new City
            {
                Name = "Belo Horizonte",
                Country = "Brasil",
                Latitude = -19.9167,
                Longitude = -43.9345
            },
            new City
            {
                Name = "Salvador",
                Country = "Brasil",
                Latitude = -12.9722,
                Longitude = -38.5108
            },
            new City
            {
                Name = "Fortaleza",
                Country = "Brasil",
                Latitude = -3.7319,
                Longitude = -38.5267
            },
            new City
            {
                Name = "Brasília",
                Country = "Brasil",
                Latitude = -15.7942,
                Longitude = -47.8822
            },
            new City
            {
                Name = "Manaus",
                Country = "Brasil",
                Latitude = -3.1190,
                Longitude = -60.0217
            },
            new City
            {
                Name = "Recife",
                Country = "Brasil",
                Latitude = -8.0476,
                Longitude = -34.8770
            }
        };

        await context.Cities.AddRangeAsync(cities);
        await context.SaveChangesAsync();
    }
}
