using Senswave.Homes.Api.Homes.Features.GetCurrentHome;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.GetHomes;
using Senswave.Homes.Api.Homes.Features.PatchHome;
using Senswave.Homes.Api.Homes.Features.PostHome;
using Senswave.Homes.Api.Homes.Features.PutHomeBroker;
using Senswave.Homes.Api.Homes.Features.Shared;
using Senswave.Homes.Application.Homes.Features.PatchHome;
using Senswave.Homes.Application.Homes.Features.PostHome;
using Senswave.Homes.Application.Homes.Features.PutHomeBroker;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.Domain.Rooms.Entities;

namespace Senswave.Homes.Api.Homes.Extensions;

public static class HomeExtensions
{
    public static HomeListItemDto ToListItemDto(this Home home, Guid userId)
    {
        var homeDto = new HomeListItemDto
        {
            Id = home.Id,
            DataSourceId = home.DataSourceId,
            Name = home.Name,
            Description = home.Description,
            Icon = home.Icon,
            IsOwner = home.OwnerId == userId
        };

        if (home.Location != null)
        {
            homeDto.Location = home.Location.ToListItemDto();
        }

        return homeDto;
    }

    public static LocationDto ToListItemDto(this Location location) => new()
    {
        Longitude = location.Longitude,
        Latitude = location.Latitude
    };

    public static HomeDto ToDto(this Home home)
    {
        var homeDto = new HomeDto
        {
            Id = home.Id,
            Name = home.Name,
            DataSourceId = home.DataSourceId,
            Description = home.Description,
            Icon = home.Icon
        };

        if (home.Location != null)
        {
            homeDto.Location = home.Location.ToListItemDto();
        }

        homeDto.Rooms = home.Rooms.Select(x => x.ToDto()).ToList();

        return homeDto;
    }

    public static RoomItemDto ToDto(this Room room) => new()
    {
        RoomId = room.Id,
        RoomName = room.Name
    };

    public static PostHomeCommand ToCommand(this CreateHomeRequest postHomeDto, Guid userId)
    {
        var postHomeCommand = new PostHomeCommand()
        {
            UserId = userId,
            Name = postHomeDto.Name,
            Description = postHomeDto.Description,
            Icon = postHomeDto.Icon,
        };

        if (postHomeDto.Latitude.HasValue)
            postHomeCommand.Latitude = postHomeDto.Latitude.Value;

        if (postHomeDto.Longitude.HasValue)
            postHomeCommand.Longitude = postHomeDto.Longitude.Value;

        return postHomeCommand;
    }

    public static PatchHomeCommand ToCommand(this PatchHomeDto patchHomeDto, Guid userId, Guid homeId)
    {
        var patchHomeCommand = new PatchHomeCommand()
        {
            HomeId = homeId,
            UserId = userId,

            Name = patchHomeDto.Name,
            Description = patchHomeDto.Description,
            Icon = patchHomeDto.Icon,
        };

        if (patchHomeDto.Latitude.HasValue)
            patchHomeCommand.Latitude = patchHomeDto.Latitude.Value;

        if (patchHomeDto.Longitude.HasValue)
            patchHomeCommand.Longitude = patchHomeDto.Longitude.Value;

        return patchHomeCommand;
    }

    public static PutHomeBrokerCommand ToCommand(this PutHomeBrokerRequest putHomeBroker, Guid userId, Guid homeId) => new()
    {
        UserId = userId,
        HomeId = homeId,
        BrokerId = putHomeBroker.BrokerId
    };

    public static CurrentHomeDto ToCurrentHomeDto(this Home home) => new()
    {
        Id = home.Id,
        DataSourceId = home.DataSourceId,
        Icon = home.Icon,
        Name = home.Name
    };
}