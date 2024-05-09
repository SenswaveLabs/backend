using Senswave.Homes.Api.Homes.Features.PostRoom;
using Senswave.Homes.Application.Homes.Features.PostRoom;

namespace Senswave.Homes.Api.Homes.Extensions;

internal static class RoomMappers
{
    internal static PostRoomCommand ToCommand(this PostRoomDto dto, Guid sessionUserId, Guid homeId)
        => new()
        {
            HomeId = homeId,
            Name = dto.Name,
            UserId = sessionUserId
        };
}
