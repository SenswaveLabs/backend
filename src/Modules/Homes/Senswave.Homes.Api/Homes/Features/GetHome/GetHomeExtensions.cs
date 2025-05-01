using Senswave.Abstractions.Resulting;
using Senswave.Homes.Api.Homes.Shared;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Rooms.Entities;

namespace Senswave.Homes.Api.Homes.Features.GetHome;

public static class GetHomeExtensionsHomeExtensions
{
    public static GetHomeResponse ToHomeResponse(this Result<Home> result, Guid userId)
    {
        var homeDto = new GetHomeResponse
        {
            Id = result.Data.Id,
            Name = result.Data.Name,
            DataSourceId = result.Data.DataSourceReference?.DataSourceId,
            Icon = result.Data.Icon,
            IsOwner = result.Data.OwnerId == userId
        };

        if (result.Data.Location != null)
        {
            homeDto.Location = result.Data.Location.ToDto();
        }

        homeDto.Rooms = result.Data.Rooms.Select(x => x.ToDto()).ToList();

        return homeDto;
    }

    public static RoomDto ToDto(this Room room) => new()
    {
        RoomId = room.Id,
        RoomName = room.Name
    };
}