using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Models;

public class RoomListDto
{
    [JsonPropertyName("items")]
    public RoomDto[] Rooms { get; set; } = [];
}
