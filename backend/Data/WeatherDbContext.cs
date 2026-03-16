using WeatherApi.Models;
using Microsoft.EntityFrameworkCore;

namespace WeatherApi.Data;

public class WeatherDbContext : DbContext
{
    public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options) { }

    public DbSet<City> Cities { get; set; }
    public DbSet<WeatherForecast> WeatherForecasts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // City configuration
        modelBuilder.Entity<City>()
            .HasKey(c => c.Id);

        modelBuilder.Entity<City>()
            .HasMany(c => c.Forecasts)
            .WithOne(w => w.City)
            .HasForeignKey(w => w.CityId)
            .OnDelete(DeleteBehavior.Cascade);

        // WeatherForecast configuration
        modelBuilder.Entity<WeatherForecast>()
            .HasKey(w => w.Id);

        modelBuilder.Entity<WeatherForecast>()
            .Property(w => w.Temperature)
            .HasPrecision(5, 2);

        modelBuilder.Entity<WeatherForecast>()
            .Property(w => w.FeelsLike)
            .HasPrecision(5, 2);

        modelBuilder.Entity<WeatherForecast>()
            .Property(w => w.WindSpeed)
            .HasPrecision(5, 2);

        modelBuilder.Entity<WeatherForecast>()
            .Property(w => w.Precipitation)
            .HasPrecision(5, 2);
    }
}
