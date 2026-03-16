using Microsoft.AspNetCore.Mvc;
using WeatherApi.Services;
using WeatherApi.DTOs;
using AutoMapper;

namespace WeatherApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;
    private readonly ICityService _cityService;
    private readonly IMapper _mapper;

    public WeatherController(IWeatherService weatherService, ICityService cityService, IMapper mapper)
    {
        _weatherService = weatherService;
        _cityService = cityService;
        _mapper = mapper;
    }

    [HttpGet("city/{cityId}/latest")]
    public async Task<ActionResult<WeatherForecastDto>> GetLatestWeatherByCity(int cityId)
    {
        var weather = await _weatherService.GetLatestWeatherByCityIdAsync(cityId);
        if (weather == null)
            return NotFound();

        return Ok(_mapper.Map<WeatherForecastDto>(weather));
    }

    [HttpGet("city/{cityId}/history")]
    public async Task<ActionResult<List<WeatherForecastDto>>> GetWeatherHistoryByCity(int cityId, [FromQuery] int days = 7)
    {
        var weatherHistory = await _weatherService.GetWeatherHistoryByCityIdAsync(cityId, days);
        return Ok(_mapper.Map<List<WeatherForecastDto>>(weatherHistory));
    }

    [HttpPost("city/{cityId}/refresh")]
    public async Task<IActionResult> RefreshWeatherData(int cityId)
    {
        try
        {
            await _weatherService.RefreshWeatherDataAsync(cityId);
            return Ok(new { message = "Weather data refreshed successfully" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
