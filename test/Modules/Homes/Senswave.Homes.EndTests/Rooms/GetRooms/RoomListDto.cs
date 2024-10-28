using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Homes.GetHomes;

public class RoomListDto
{
    [JsonPropertyName("items")]
    public RoomDto[] Rooms { get; set; } = [];
}
