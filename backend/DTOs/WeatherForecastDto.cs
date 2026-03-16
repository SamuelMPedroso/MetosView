namespace WeatherApi.DTOs;

public class WeatherForecastDto
{
    public int Id { get; set; }
    public int CityId { get; set; }
    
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
}
