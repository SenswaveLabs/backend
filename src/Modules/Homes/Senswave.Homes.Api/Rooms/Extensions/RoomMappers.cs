using Senswave.Homes.Api.Rooms.Features.PatchRoom;
using Senswave.Homes.Api.Rooms.Features.PostRoom;
using Senswave.Homes.Application.Rooms.Features.PatchRoom;
using Senswave.Homes.Application.Rooms.Features.PostRoom;

namespace Senswave.Homes.Api.Rooms.Extensions;

internal static class RoomMappers
{
    internal static PostRoomCommand ToCommand(this PostRoomDto dto, Guid sessionUserId, Guid homeId)
        => new()
        {
            HomeId = homeId,
            Name = dto.Name,
            UserId = sessionUserId
        };

    internal static PatchRoomCommand ToCommand(this PatchRoomDto dto, Guid sessionUserId, Guid roomId)
        => new()
        {
            Name = dto.Name,
            RoomId = roomId,
            UserId = sessionUserId
        };
}
