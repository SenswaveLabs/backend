using Senswave.Homes.Application.Features.GetHomes;
using Senswave.Homes.Application.Features.Shared;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Application.Extensions;

public static class HomeMappers
{
    public static HomeListItemDto ToListItemDto(this Home home)
    {
        // TODO: Why Location is null if there is Location with this LocationId in the database
        var homeDto = new HomeListItemDto
        {
            Id = home.Id,
            Name = home.Name,
            Description = home.Description,
            Icon = home.Icon,
        };
        
        if (home.Location != null)
        {
            homeDto.Location = home.Location.ToListItemDto();
        }

        return homeDto;
    }
    
    public static LocationDto ToListItemDto(this Location location)
    {
        return new LocationDto
        {
            Id = location.Id,
            Country = location.Country,
            City = location.City,
            Street = location.Street,
            HouseNumber = location.HouseNumber,
            GeographicLocalisation = location.GeographicLocalisation.ToListItemDto()
        };
    }
    
    public static GeographicLocalisationDto ToListItemDto(this GeographicLocalisation geoLocation)
    {
        return new GeographicLocalisationDto
        {
            Longitude = geoLocation.Longitude,
            Latitude = geoLocation.Latitude
        };
    }
}