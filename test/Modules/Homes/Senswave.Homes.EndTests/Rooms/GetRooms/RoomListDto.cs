using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Rooms.GetRooms;

public class RoomListDto
{
    [JsonPropertyName("items")]
    public RoomDto[] Rooms { get; set; } = [];
}
