using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Models;

internal class PostRoomResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}
