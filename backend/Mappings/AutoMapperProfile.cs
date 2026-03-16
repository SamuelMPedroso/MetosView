using AutoMapper;
using WeatherApi.Models;
using WeatherApi.DTOs;

namespace WeatherApi.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<City, CityDto>();
        CreateMap<CreateCityDto, City>();

        CreateMap<WeatherForecast, WeatherForecastDto>();
    }
}
