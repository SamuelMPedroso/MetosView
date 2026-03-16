using Microsoft.AspNetCore.Mvc;
using WeatherApi.Services;
using WeatherApi.DTOs;
using AutoMapper;

namespace WeatherApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;
    private readonly IWeatherService _weatherService;
    private readonly IMapper _mapper;

    public CitiesController(ICityService cityService, IWeatherService weatherService, IMapper mapper)
    {
        _cityService = cityService;
        _weatherService = weatherService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<CityDto>>> GetAllCities()
    {
        var cities = await _cityService.GetAllCitiesAsync();
        return Ok(_mapper.Map<List<CityDto>>(cities));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CityDto>> GetCityById(int id)
    {
        var city = await _cityService.GetCityByIdAsync(id);
        if (city == null)
            return NotFound();

        return Ok(_mapper.Map<CityDto>(city));
    }

    [HttpPost]
    public async Task<ActionResult<CityDto>> CreateCity([FromBody] CreateCityDto createCityDto)
    {
        var city = await _cityService.CreateCityAsync(
            createCityDto.Name,
            createCityDto.Country,
            createCityDto.Latitude,
            createCityDto.Longitude
        );

        return CreatedAtAction(nameof(GetCityById), new { id = city.Id }, _mapper.Map<CityDto>(city));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CityDto>> UpdateCity(int id, [FromBody] CreateCityDto updateCityDto)
    {
        try
        {
            var city = await _cityService.UpdateCityAsync(
                id,
                updateCityDto.Name,
                updateCityDto.Country,
                updateCityDto.Latitude,
                updateCityDto.Longitude
            );

            return Ok(_mapper.Map<CityDto>(city));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCity(int id)
    {
        try
        {
            await _cityService.DeleteCityAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
