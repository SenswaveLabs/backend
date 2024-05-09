using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.HomesTests.PostRoom;

internal class PostRoomResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}
