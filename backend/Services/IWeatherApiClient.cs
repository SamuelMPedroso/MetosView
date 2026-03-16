using WeatherApi.Models;

namespace WeatherApi.Services;

public interface IWeatherApiClient
{
    Task<WeatherData?> GetCurrentWeatherAsync(double latitude, double longitude);
    Task<WeatherData?> GetWeatherByCityAsync(string cityName);
}

public class WeatherApiClient : IWeatherApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public WeatherApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<WeatherData?> GetCurrentWeatherAsync(double latitude, double longitude)
    {
        try
        {
            var baseUrl = _configuration["WeatherApi:BaseUrl"];
            var apiKey = _configuration["WeatherApi:ApiKey"];
            var url = $"{baseUrl}/weather?lat={latitude}&lon={longitude}&appid={apiKey}&units=metric";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return ParseWeatherJson(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching weather: {ex.Message}");
            return null;
        }
    }

    public async Task<WeatherData?> GetWeatherByCityAsync(string cityName)
    {
        try
        {
            var baseUrl = _configuration["WeatherApi:BaseUrl"];
            var apiKey = _configuration["WeatherApi:ApiKey"];
            var url = $"{baseUrl}/weather?q={cityName}&appid={apiKey}&units=metric";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return ParseWeatherJson(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching weather: {ex.Message}");
            return null;
        }
    }

    private WeatherData? ParseWeatherJson(string json)
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            var root = doc.RootElement;

            var weather = new WeatherData
            {
                Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
                FeelsLike = root.GetProperty("main").GetProperty("feels_like").GetDouble(),
                Humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
                Pressure = root.GetProperty("main").GetProperty("pressure").GetDouble(),
                WindSpeed = root.GetProperty("wind").GetProperty("speed").GetDouble(),
                CloudPercentage = root.GetProperty("clouds").GetProperty("all").GetInt32(),
                Description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? "",
                WeatherMain = root.GetProperty("weather")[0].GetProperty("main").GetString() ?? "",
                IconUrl = $"https://openweathermap.org/img/wn/{root.GetProperty("weather")[0].GetProperty("icon").GetString()}@2x.png",
            };

            if (root.TryGetProperty("rain", out var rain) && rain.TryGetProperty("1h", out var oneHourRain))
            {
                weather.Precipitation = oneHourRain.GetDouble();
            }

            return weather;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error parsing weather JSON: {ex.Message}");
            return null;
        }
    }
}

public class WeatherData
{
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
