namespace WeatherApi.Models;

public class WeatherForecast
{
    public int Id { get; set; }
    public int CityId { get; set; }
    public City? City { get; set; }
    
    public DateTime Date { get; set; }
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public int Humidity { get; set; }
    public double Pressure { get; set; }
    public double WindSpeed { get; set; }
    public int CloudPercentage { get; set; }
    public double Precipitation { get; set; }
    public string Description { get; set; } = string.Empty;
    public string WeatherMain { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
