using Senswave.Homes.Api.Homes.Features.PatchRoom;
using Senswave.Homes.Api.Homes.Features.PostRoom;
using Senswave.Homes.Application.Homes.Features.PatchRoom;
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

    internal static PatchRoomCommand ToCommand(this PatchRoomDto dto, Guid sessionUserId, Guid roomId) 
        => new()
        {
            Name = dto.Name,
            RoomId = roomId,
            UserId = sessionUserId
        };
}
