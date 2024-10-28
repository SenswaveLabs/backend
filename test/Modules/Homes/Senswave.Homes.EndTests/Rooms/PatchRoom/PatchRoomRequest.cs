using MassTransit.Context;

namespace Senswave.Homes.EndTests.Rooms.PatchRoom;

internal class PatchRoomRequest
{
    public string Name { get; set; } = string.Empty;
}
