using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Rooms.PostRoom;

internal class PostRoomResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}
