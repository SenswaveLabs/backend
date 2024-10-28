using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.GetHomes;
using Senswave.Homes.Api.Homes.Features.PatchHome;
using Senswave.Homes.Api.Homes.Features.PostHome;
using Senswave.Homes.Api.Homes.Features.PostHomeInvitation;
using Senswave.Homes.Api.Homes.Features.PutHomeBroker;
using Senswave.Homes.Api.Homes.Features.Shared;
using Senswave.Homes.Application.Homes.Features.PatchHome;
using Senswave.Homes.Application.Homes.Features.PostHome;
using Senswave.Homes.Application.Homes.Features.PostHomeInvitation;
using Senswave.Homes.Application.Homes.Features.PutHomeBroker;
using Senswave.Homes.Application.Homes.Features.PutHomeLocation;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.Domain.Rooms.Entities;

namespace Senswave.Homes.Api.Homes.Extensions;

public static class HomeMappers
{
    public static HomeListItemDto ToListItemDto(this Home home, Guid userId)
    {
        var homeDto = new HomeListItemDto
        {
            Id = home.Id,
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
        Country = location.Country,
        City = location.City,
        Street = location.Street,
        HouseNumber = location.HouseNumber,
        Longitude = location.Longitude,
        Latitude = location.Latitude
    };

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

        homeDto.Rooms = home.Rooms.Select(x => x.ToDto()).ToList();
        
        return homeDto;
    }

    public static RoomItemDto ToDto(this Room room)
    {
        return new RoomItemDto
        {
            RoomId = room.Id,
            RoomName = room.Name
        };
    }

    public static PostHomeCommand ToCommand(this PostHomeDto postHomeDto, Guid userId) => new()
    {
        UserId = userId,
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

    public static PatchHomeCommand ToCommand(this PatchHomeDto patchHomeDto, Guid userId, Guid homeId) => new()
    {
        HomeId = homeId,
        UserId = userId,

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

    public static PutHomeBrokerCommand ToCommand(this PutHomeBrokerRequest putHomeBroker, Guid userId, Guid homeId) => new()
    {
        UserId = userId,
        HomeId = homeId,
        BrokerId = putHomeBroker.BrokerId
    };

    public static PutHomeLocationCommand ToPutHomeLocationCommand(this LocationDto locationDto, Guid ownerId,
        Guid homeId)
        => new()
        {
            HomeId = homeId,
            OwnerId = ownerId,
            Country = locationDto.Country,
            City = locationDto.City,
            Street = locationDto.Street,
            HouseNumber = locationDto.HouseNumber,
            Longitude = locationDto.Longitude,
            Latitude = locationDto.Latitude
        };

    public static PostHomeInvitationCommand ToCommand(this HomeInvitationDto invitationDto, Guid ownerId, Guid homeId)
        => new PostHomeInvitationCommand()
        {
            OwnerId = ownerId,
            HomeId = homeId,
            FriendEmail = invitationDto.FriendEmail,
            SharingType = invitationDto.SharingType.ToSharingType()
        };
    
    public static HomeSharingType? ToSharingType(this string type) => type switch
    {
        "Manage" => HomeSharingType.Manage,
        "Get" => HomeSharingType.Get,
        _ => null
    };




}