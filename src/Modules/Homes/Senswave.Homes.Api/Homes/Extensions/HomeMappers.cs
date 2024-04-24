using ClassLibrary1.Homes.Features.GetHomes;
using ClassLibrary1.Homes.Features.PostHome;
using ClassLibrary1.Homes.Features.Shared;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.PatchHome;
using Senswave.Homes.Application.Homes.Features.PatchHome;
using Senswave.Homes.Application.Homes.Features.PostHome;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace ClassLibrary1.Homes.Extensions;

public static class HomeMappers
{
    public static HomeListItemDto ToListItemDto(this Home home)
    {
        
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

    public static HomeDto ToDto(this Home home)
    {
        var homeDto = new HomeDto
        {
            Id = home.Id,
            Name = home.Name,
            DefaultBrokerId = home.DefaultBrokerId,
            Description = home.Description,
            Icon = home.Icon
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

    public static PostHomeCommand ToCommand(this PostHomeDto postHomeDto, string UserId)
    {
        return new PostHomeCommand
        {
            OwnerId = UserId,
            Name = postHomeDto.Name,
            Description = postHomeDto.Description,
            Icon = postHomeDto.Icon,
            
            Country = postHomeDto.Country,
            City = postHomeDto.City,
            Street = postHomeDto.Street,
            HouseNumber = postHomeDto.HouseNumber,
            
            Latitude = postHomeDto.Latitude,
            Longitude = postHomeDto.Longitude
        };
    }

    public static PatchHomeCommand ToCommand(this PatchHomeDto patchHomeDto, string UserID, Guid HomeId)
    {
        return new PatchHomeCommand
        {
            HomeId = HomeId,
            OwnerId = UserID,

            Name = patchHomeDto.Name,
            Description = patchHomeDto.Description,
            Icon = patchHomeDto.Icon,
            Country = patchHomeDto.Country,
            City = patchHomeDto.City,
            Street = patchHomeDto.Street,
            HouseNumber = patchHomeDto.HouseNumber,
            Latitude = patchHomeDto.Latitude,
            Longitude = patchHomeDto.Longitude
        };
    }

    public static PatchHomeDto ToPatchResponse(this Home home)
    {
        return new PatchHomeDto
        {
            Name = home.Name,
            Description = home.Description,
            Icon = home.Icon,
            Country = home.Location.Country,
            City = home.Location.City,
            Street = home.Location.Street,
            HouseNumber = home.Location.HouseNumber,
            Latitude = home.Location.GeographicLocalisation.Latitude,
            Longitude = home.Location.GeographicLocalisation.Longitude
        };
    }
    
}