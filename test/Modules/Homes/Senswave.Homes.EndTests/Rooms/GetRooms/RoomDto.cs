using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Homes.GetHomes;

public class RoomDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("namse")]
    public string Name { get; set; }
}
